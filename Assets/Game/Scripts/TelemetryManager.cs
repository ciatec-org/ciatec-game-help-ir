using System;
using System.Globalization;
using System.IO;
using UnityEngine;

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

    // Variáveis para detectar retorno de caminho (backtrack)
    private Vector3 direcaoReferencia;
    private float distanciaDesdeReferencia = 0f;
    private Vector3 ultimaPosicao;
    private float cooldownBacktrack = 0f;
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
            ultimaPosicao = roboTransform.position;
            ultimaPosicaoAmostra = roboTransform.position;
            direcaoReferencia = roboTransform.forward;
        }

        RegistrarEvento("phase_start", $"fase:{numFase}");
    }

    void Update()
    {
        if (!sessaoAtiva || roboTransform == null || Time.timeScale == 0f) return;

        if (cooldownBacktrack > 0f)
            cooldownBacktrack -= Time.deltaTime;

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

    private void VerificarBacktrack()
    {
        // Voltar do setor sem pacote para buscar outra caixa é navegação normal, não backtrack
        if (cicloEntregaManager != null && !cicloEntregaManager.estaCarregandoPacote)
        {
            ultimaPosicao = roboTransform.position;
            direcaoReferencia = roboTransform.forward;
            distanciaDesdeReferencia = 0f;
            return;
        }

        float deslocamento = Vector3.Distance(roboTransform.position, ultimaPosicao);
        ultimaPosicao = roboTransform.position;

        if (deslocamento > 0.005f)
        {
            distanciaDesdeReferencia += deslocamento;
            // Após andar pelo menos 1.5m em um corredor, verifica se inverteu > 145 graus
            if (distanciaDesdeReferencia >= 1.5f && cooldownBacktrack <= 0f)
            {
                float angulo = Vector3.Angle(direcaoReferencia, roboTransform.forward);
                if (angulo >= 145f)
                {
                    string posX = roboTransform.position.x.ToString("F1", CultureInfo.InvariantCulture);
                    string posZ = roboTransform.position.z.ToString("F1", CultureInfo.InvariantCulture);
                    RegistrarEvento("backtrack_detected", $"posicao:({posX},{posZ})");
                    direcaoReferencia = roboTransform.forward;
                    distanciaDesdeReferencia = 0f;
                    cooldownBacktrack = 3f; // Evita registros duplicados na mesma curva
                }
            }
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

        if ((tipoEvento == "package_collected" || tipoEvento == "delivery_completed") && roboTransform != null)
        {
            direcaoReferencia = roboTransform.forward;
            distanciaDesdeReferencia = 0f;
            cooldownBacktrack = 2f;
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

        string json = JsonUtility.ToJson(relatorioAtual, true);
        File.WriteAllText(caminhoArquivoSessao, json);
        UltimoArquivoSalvo = caminhoArquivoSessao;
        PlayerPrefs.SetString("UltimoArquivoTelemetria", caminhoArquivoSessao);
        PlayerPrefs.Save();

        Debug.Log($"[Telemetria Offline-First] Salvo em: {caminhoArquivoSessao}");
    }
}