using System;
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

    // Variáveis para detectar retorno de caminho (backtrack)
    private Vector3 direcaoReferencia;
    private float distanciaDesdeReferencia = 0f;
    private Vector3 ultimaPosicao;
    private float cooldownBacktrack = 0f;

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

        tempoInicioFase = Time.time;
        sessaoAtiva = true;

        if (roboTransform != null)
        {
            ultimaPosicao = roboTransform.position;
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
        float velocidade = (roboRigidbody != null) ? roboRigidbody.linearVelocity.magnitude : 0f;
        bool temInput = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f ||
                        Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f ||
                        velocidade > 0.05f;

        AmostraContinua amostra = new AmostraContinua
        {
            tempoDecorrido = Mathf.Round((Time.time - tempoInicioFase) * 1000f) / 1000f,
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
                    RegistrarEvento("backtrack_detected", $"posicao:({roboTransform.position.x:F1},{roboTransform.position.z:F1})");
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

        string json = JsonUtility.ToJson(relatorioAtual, true);
        string nomeArquivo = $"helpir_telemetria_fase{relatorioAtual.phase_number}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
        string caminhoCompleto = Path.Combine(Application.persistentDataPath, nomeArquivo);

        File.WriteAllText(caminhoCompleto, json);
        UltimoArquivoSalvo = caminhoCompleto;
        PlayerPrefs.SetString("UltimoArquivoTelemetria", caminhoCompleto);
        PlayerPrefs.Save();

        Debug.Log($"[Telemetria Offline-First] Salvo em: {caminhoCompleto}");
    }
}