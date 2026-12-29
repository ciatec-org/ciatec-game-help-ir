using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace HelpIR
{
    public class TelemetryManager : MonoBehaviour
    {
        public static TelemetryManager Instance { get; private set; }

        [Header("Referências da Cena")]
        public Transform roboTransform;
        public Rigidbody roboRigidbody;

        [Header("Taxa de Amostragem Contínua (segundos)")]
        public float intervaloAmostragem = 0.1f; // 10 amostras por segundo

        private RelatorioSessaoTelemetria relatorioAtual;
        private float tempoInicioFase;
        private float cronometroAmostra;
        private bool sessaoAtiva = false;
        private string caminhoArquivoSessao;

        // Referências para input touch e estado de entrega
        private RoboController roboController;
        private CicloEntregaManager cicloEntregaManager;

        // Variáveis para velocidade por deslocamento entre amostras
        private Vector3 ultimaPosicaoAmostra;
        private float ultimoTempoAmostra;

        [Header("Detecção de Backtrack (por trajetória)")]
        [Tooltip("Distância mínima (m) voltando por um trecho já percorrido na mesma entrega.")]
        public float distanciaMinimaBacktrack = 1.5f;
        [Tooltip("Raio (m) para considerar que o robô passou pelo mesmo trecho.")]
        public float raioCorrespondenciaCaminho = 1.0f;
        [Tooltip("Espaçamento mínimo (m) entre pontos salvos da trajetória.")]
        public float distanciaMinimaEntrePontos = 0.25f;
        [Tooltip("Raio automático (m) ao redor da coleta usado se não houver AreaDoca na cena.")]
        public float raioAreaDocaFallback = 2.5f;

        // Variáveis para detectar retorno de caminho (backtrack)
        private readonly List<Vector2> pontosRotaEntrega = new List<Vector2>();
        private readonly List<float> distanciasAcumuladasEntrega = new List<float>();
        private bool temAreaDocaNaCena = false;
        private bool roboNaDoca = false;
        private bool aguardandoSairDaDoca = false;
        private Vector2 posicaoColetaPacote;
        private bool emRetornoBacktrack = false;
        private bool backtrackRegistradoNesteRetorno = false;
        private float ultimoEventoFumaca = -10f;

        public static string UltimoArquivoSalvo { get; private set; }

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            IniciarSessaoTelemetria();
        }

        public void IniciarSessaoTelemetria()
        {
            int numFase = (GameManager.Instance != null && GameManager.Instance.faseAtualSelecionada != null)
                ? GameManager.Instance.faseAtualSelecionada.numeroFase
                : 1;

            relatorioAtual = new RelatorioSessaoTelemetria
            {
                session_id = Guid.NewGuid().ToString(),
                phase_number = numFase,
                start_timestamp = DateTime.UtcNow.ToString("o")
            };

            string nomeArquivo = $"helpir_telemetria_fase{numFase}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            caminhoArquivoSessao = Path.Combine(Application.persistentDataPath, nomeArquivo);

            tempoInicioFase = Time.time;
            ultimoTempoAmostra = Time.time;
            sessaoAtiva = true;

            if (roboTransform != null)
            {
                roboController = roboTransform.GetComponent<RoboController>();
                cicloEntregaManager = roboTransform.GetComponent<CicloEntregaManager>();
                ultimaPosicaoAmostra = roboTransform.position;
            }
            temAreaDocaNaCena = FindAnyObjectByType<AreaDoca>(FindObjectsInactive.Include) != null;
            aguardandoSairDaDoca = false;
            ResetarRastreioBacktrack();

            RegistrarEvento("phase_start", $"fase:{numFase}");
        }

        void Update()
        {
            if (!sessaoAtiva || roboTransform == null || Time.timeScale == 0f) return;

            // 1. Gravação contínua periódica (posição, orientação, velocidade e input)
            cronometroAmostra += Time.deltaTime;
            if (cronometroAmostra >= intervaloAmostragem)
            {
                cronometroAmostra = 0f;
                GravarAmostraContinua();
            }

            // 2. Detecção automática de retorno de caminho (backtrack_detected)
            VerificarBacktrack();
        }

        private void GravarAmostraContinua()
        {
            float agora = Time.time;
            float dt = agora - ultimoTempoAmostra;
            float velocidade = 0f;
            if (dt > 0.0001f)
            {
                float distancia = Vector3.Distance(roboTransform.position, ultimaPosicaoAmostra);
                velocidade = distancia / dt;
            }
            ultimaPosicaoAmostra = roboTransform.position;
            ultimoTempoAmostra = agora;

            bool temInput = (roboController != null && roboController.TemInputAtivo()) ||
                            Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f ||
                            Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f ||
                            velocidade > 0.05f;

            AmostraContinua amostra = new AmostraContinua
            {
                tempoDecorrido = Mathf.Round((agora - tempoInicioFase) * 1000f) / 1000f,
                pos_x = Mathf.Round(roboTransform.position.x * 100f) / 100f,
                pos_y = Mathf.Round(roboTransform.position.y * 100f) / 100f,
                pos_z = Mathf.Round(roboTransform.position.z * 100f) / 100f,
                robot_orientation = Mathf.Round(roboTransform.eulerAngles.y * 10f) / 10f,
                robot_velocity = Mathf.Round(velocidade * 100f) / 100f,
                input_active = temInput
            };

            relatorioAtual.amostrasContinuas.Add(amostra);
        }

        public void DefinirRoboNaDoca(bool naDoca)
        {
            roboNaDoca = naDoca;
            if (naDoca)
                ResetarRastreioBacktrack();
        }

        private void ResetarRastreioBacktrack()
        {
            pontosRotaEntrega.Clear();
            distanciasAcumuladasEntrega.Clear();
            emRetornoBacktrack = false;
            backtrackRegistradoNesteRetorno = false;
        }

        private void VerificarBacktrack()
        {
            // Só conta depois de sair da doca com a caixa e antes de entregar
            if (roboNaDoca || (cicloEntregaManager != null && !cicloEntregaManager.estaCarregandoPacote))
            {
                ResetarRastreioBacktrack();
                return;
            }

            Vector2 posAtual = new Vector2(roboTransform.position.x, roboTransform.position.z);

            // Fallback automático caso não exista um trigger AreaDoca configurado na cena
            if (!temAreaDocaNaCena && aguardandoSairDaDoca)
            {
                if (Vector2.Distance(posAtual, posicaoColetaPacote) <= raioAreaDocaFallback)
                {
                    ResetarRastreioBacktrack();
                    return;
                }
                aguardandoSairDaDoca = false;
            }

            if (pontosRotaEntrega.Count == 0)
            {
                pontosRotaEntrega.Add(posAtual);
                distanciasAcumuladasEntrega.Add(0f);
                return;
            }

            int ultimoIndice = pontosRotaEntrega.Count - 1;
            float distAteUltimo = Vector2.Distance(posAtual, pontosRotaEntrega[ultimoIndice]);
            float distanciaTotal = distanciasAcumuladasEntrega[ultimoIndice];

            // Ignora a ponta recente (> raioCorrespondenciaCaminho) para não disparar andando reto ou em curva de 90°
            int indiceAntigoMaisProximo = -1;
            float distAntigoMaisProximo = float.MaxValue;
            float menorDistQualquer = distAteUltimo;

            for (int i = 0; i < pontosRotaEntrega.Count; i++)
            {
                float d = Vector2.Distance(posAtual, pontosRotaEntrega[i]);
                if (d < menorDistQualquer)
                    menorDistQualquer = d;

                float trechoAtras = distanciaTotal - distanciasAcumuladasEntrega[i];
                if (trechoAtras >= raioCorrespondenciaCaminho + 0.15f && d < distAntigoMaisProximo)
                {
                    distAntigoMaisProximo = d;
                    indiceAntigoMaisProximo = i;
                }
            }

            // Voltando sobre um trecho já percorrido nessa entrega (funciona de frente e de ré)
            if (indiceAntigoMaisProximo >= 0 && distAntigoMaisProximo <= raioCorrespondenciaCaminho)
            {
                if (!emRetornoBacktrack)
                {
                    emRetornoBacktrack = true;
                    backtrackRegistradoNesteRetorno = false;
                }

                float distanciaRetornada = distanciaTotal - distanciasAcumuladasEntrega[indiceAntigoMaisProximo];

                if (!backtrackRegistradoNesteRetorno && distanciaRetornada >= distanciaMinimaBacktrack)
                {
                    string posX = roboTransform.position.x.ToString("F1", CultureInfo.InvariantCulture);
                    string posZ = roboTransform.position.z.ToString("F1", CultureInfo.InvariantCulture);
                    string distStr = distanciaRetornada.ToString("F1", CultureInfo.InvariantCulture);
                    RegistrarEvento("backtrack_detected", $"posicao:({posX},{posZ})|retorno:{distStr}m");
                    backtrackRegistradoNesteRetorno = true;
                }
                return;
            }

            // Saiu completamente da rota antiga: retoma registro em terreno novo
            if (emRetornoBacktrack)
            {
                if (menorDistQualquer > raioCorrespondenciaCaminho)
                {
                    emRetornoBacktrack = false;
                    backtrackRegistradoNesteRetorno = false;
                    pontosRotaEntrega.Add(posAtual);
                    distanciasAcumuladasEntrega.Add(distanciaTotal + distAteUltimo);
                }
                return;
            }

            // Avanço normal: salva novo ponto ao andar pelo menos distanciaMinimaEntrePontos
            if (distAteUltimo >= distanciaMinimaEntrePontos)
            {
                pontosRotaEntrega.Add(posAtual);
                distanciasAcumuladasEntrega.Add(distanciaTotal + distAteUltimo);
            }
        }

        public void RegistrarEvento(string tipoEvento, string detalhe = "")
        {
            if (!sessaoAtiva || relatorioAtual == null) return;

            if (tipoEvento == "sign_occluded_encountered")
            {
                if (Time.time - ultimoEventoFumaca < 4f) return;
                ultimoEventoFumaca = Time.time;
            }

            if (tipoEvento == "package_collected")
            {
                ResetarRastreioBacktrack();
                if (roboTransform != null)
                {
                    posicaoColetaPacote = new Vector2(roboTransform.position.x, roboTransform.position.z);
                    aguardandoSairDaDoca = !temAreaDocaNaCena;
                }
            }
            else if (tipoEvento == "delivery_completed")
            {
                aguardandoSairDaDoca = false;
                ResetarRastreioBacktrack();
            }

            EventoTelemetria novoEvento = new EventoTelemetria
            {
                tempoDecorrido = Mathf.Round((Time.time - tempoInicioFase) * 1000f) / 1000f,
                timestampISO = DateTime.UtcNow.ToString("o"),
                event_type = tipoEvento,
                detalhe = detalhe
            };

            relatorioAtual.eventos.Add(novoEvento);
            Debug.Log($"[Telemetria] {novoEvento.tempoDecorrido:F2}s | {tipoEvento} | {detalhe}");
        }

        public void FinalizarESalvarSessao(string motivoFim = "phase_completed")
        {
            if (!sessaoAtiva) return;

            RegistrarEvento(motivoFim);
            RegistrarEvento("phase_end");
            relatorioAtual.end_timestamp = DateTime.UtcNow.ToString("o");
            sessaoAtiva = false;

            SalvarArquivoLocal();
        }

        public void SalvarArquivoLocal()
        {
            if (relatorioAtual == null) return;

            if (string.IsNullOrEmpty(caminhoArquivoSessao))
            {
                string nomeArquivo = $"helpir_telemetria_fase{relatorioAtual.phase_number}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                caminhoArquivoSessao = Path.Combine(Application.persistentDataPath, nomeArquivo);
            }

            string diretorio = Path.GetDirectoryName(caminhoArquivoSessao);
            if (!string.IsNullOrEmpty(diretorio) && !Directory.Exists(diretorio))
            {
                Directory.CreateDirectory(diretorio);
            }

            string json = JsonUtility.ToJson(relatorioAtual, true);
            File.WriteAllText(caminhoArquivoSessao, json);
            UltimoArquivoSalvo = caminhoArquivoSessao;
            PlayerPrefs.SetString("UltimoArquivoTelemetria", caminhoArquivoSessao);
            PlayerPrefs.Save();

            Debug.Log($"[Telemetria Offline-First] Salvo em: {caminhoArquivoSessao}");
        }
    }
}
