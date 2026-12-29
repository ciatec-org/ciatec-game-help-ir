using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HelpIR
{
    public class MenuPrincipalController : MonoBehaviour
    {
        [Header("Painéis de UI")]
        [SerializeField] private GameObject painelOptions;
        [SerializeField] private GameObject painelSelecaoFases;

        [Header("Botões do Menu")]
        [SerializeField] private Button botaoJogar;
        [SerializeField] private Button botaoTutorial;
        [SerializeField] private Button botaoConfiguracoes;
        [SerializeField] private Button botaoSair;

        private void Awake()
        {
            if (botaoJogar != null)
                botaoJogar.onClick.AddListener(ClicarStart);

            if (botaoTutorial != null)
                botaoTutorial.onClick.AddListener(ClicarTutorial);

            if (botaoConfiguracoes != null)
                botaoConfiguracoes.onClick.AddListener(ClicarOptions);

            if (botaoSair != null)
                botaoSair.onClick.AddListener(ClicarExit);
        }

        public void ClicarStart()
        {
            if (painelSelecaoFases != null)
                painelSelecaoFases.SetActive(true);
        }

        public void FecharSelecaoFases()
        {
            if (painelSelecaoFases != null)
                painelSelecaoFases.SetActive(false);
        }

        public void ClicarTutorial()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.SelecionarTutorial();

            SceneManager.LoadScene("Gameplay");
        }

        public void ClicarOptions()
        {
            if (painelOptions != null)
                painelOptions.SetActive(true);
        }

        public void FecharOptions()
        {
            if (painelOptions != null)
                painelOptions.SetActive(false);
        }

        public void ClicarExit()
        {
            Application.Quit();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
    }
}
