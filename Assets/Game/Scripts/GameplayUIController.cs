using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace HelpIR
{
    public class GameplayUIController : MonoBehaviour
    {
        public static GameplayUIController Instance { get; private set; }

        [Header("Elementos do HUD Minimalista")]
        public Image imgIndicadorPacote;
        public TMP_Text txtStatusPacote;
        public TMP_Text txtContadorEntregas;
        public Color corSemPacote = new Color(0.85f, 0.85f, 0.85f, 0.6f);

        [Header("Painéis Sobrepostos")]
        public GameObject painelPausa;
        public GameObject painelConfiguracoes;
        public GameObject painelConclusao;
        public TMP_Text txtResumoConclusao;

        void Awake()
        {
            Instance = this;
            Time.timeScale = 1f; // Garante que o jogo sempre comece despausado
        }

        void Start()
        {
            if (painelPausa != null) painelPausa.SetActive(false);
            if (painelConfiguracoes != null) painelConfiguracoes.SetActive(false);
            if (painelConclusao != null) painelConclusao.SetActive(false);

            AtualizarIndicadorPacote(false, corSemPacote, "");
        }

        // --- Atualização do HUD ---

        public void AtualizarContadorEntregas(int concluidas, int necessarias)
        {
            if (txtContadorEntregas != null)
                txtContadorEntregas.text = $"{concluidas} / {necessarias}";
        }

        public void AtualizarIndicadorPacote(bool carregando, Color corPacote, string nomeCor)
        {
            if (imgIndicadorPacote != null)
                imgIndicadorPacote.color = carregando ? corPacote : corSemPacote;

            if (txtStatusPacote != null)
                txtStatusPacote.text = carregando ? nomeCor : "";
        }

        // --- Controles do Menu de Pausa ---

        public void PausarJogo()
        {
            TelemetryManager.Instance?.RegistrarEvento("pause");
            TelemetryManager.Instance?.SalvarArquivoLocal(); // Garante backup se o jogador fechar o app
            if (painelPausa != null) painelPausa.SetActive(true);
            Time.timeScale = 0f; // Congela o tempo da partida
        }

        public void ContinuarJogo()
        {
            TelemetryManager.Instance?.RegistrarEvento("resume");
            if (painelConfiguracoes != null) painelConfiguracoes.SetActive(false);
            if (painelPausa != null) painelPausa.SetActive(false);
            Time.timeScale = 1f; // Retoma o tempo normal
        }

        public void ReiniciarFase()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void AbrirConfiguracoes()
        {
            if (painelConfiguracoes != null)
                painelConfiguracoes.SetActive(true);
        }

        public void SairParaMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Menu");
        }

        // --- Tela de Conclusão de Fase ---

        public void MostrarTelaConclusao(int entregasRealizadas)
        {
            Time.timeScale = 0f;
            if (painelConclusao != null)
            {
                painelConclusao.SetActive(true);
                if (txtResumoConclusao != null)
                    txtResumoConclusao.text = $"Muito bem!\n{entregasRealizadas} entregas realizadas!";
            }
        }

        public void AvancarAposConclusao()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Results");
        }
    }
}
