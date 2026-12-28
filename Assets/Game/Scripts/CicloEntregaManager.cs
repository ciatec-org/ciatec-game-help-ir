using UnityEngine;

namespace HelpIR
{
    public class CicloEntregaManager : MonoBehaviour
    {
        [Header("Visual da Caixa no Robô")]
        public GameObject pacoteCarregadoVisual;
        public Material matAzul;
        public Material matVerde;
        public Material matAmarelo;

        [Header("Regras da Fase")]
        public int entregasNecessarias = 3;
        public int entregasConcluidas = 0;

        [HideInInspector] public bool estaCarregandoPacote = false;
        private CorSetor corAtualCarregada;
        private PacoteColetavel ultimoPacoteColetado;

        void Start()
        {
            if (GameManager.Instance != null && GameManager.Instance.faseAtualSelecionada != null)
            {
                entregasNecessarias = GameManager.Instance.faseAtualSelecionada.entregasParaVencer;
            }

            if (GameplayUIController.Instance != null)
            {
                GameplayUIController.Instance.AtualizarContadorEntregas(entregasConcluidas, entregasNecessarias);
            }
        }

        public void ColetarPacote(PacoteColetavel pacote)
        {
            estaCarregandoPacote = true;
            corAtualCarregada = pacote.corDoPacote;
            TelemetryManager.Instance?.RegistrarEvento("package_collected", $"cor_pacote:{corAtualCarregada}");
            ultimoPacoteColetado = pacote;

            pacote.gameObject.SetActive(false);

            Material matEscolhido = ObterMaterialPorCor(corAtualCarregada);
            if (pacoteCarregadoVisual != null)
            {
                pacoteCarregadoVisual.SetActive(true);
                MeshRenderer render = pacoteCarregadoVisual.GetComponent<MeshRenderer>();
                if (render != null) render.material = matEscolhido;
            }

            if (GameplayUIController.Instance != null)
            {
                Color corHUD = (matEscolhido != null) ? matEscolhido.color : Color.blue;
                GameplayUIController.Instance.AtualizarIndicadorPacote(true, corHUD, corAtualCarregada.ToString());
            }
        }

        public void TentarEntregarNoSetor(CorSetor corDoSetor)
        {
            TelemetryManager.Instance?.RegistrarEvento("delivery_attempted", $"setor_tentado:{corDoSetor}|setor_alvo:{corAtualCarregada}");
            if (corDoSetor == corAtualCarregada)
            {
                estaCarregandoPacote = false;
                entregasConcluidas++;
                TelemetryManager.Instance?.RegistrarEvento("delivery_completed", $"total_entregas:{entregasConcluidas}");

                if (pacoteCarregadoVisual != null)
                    pacoteCarregadoVisual.SetActive(false);

                if (GameplayUIController.Instance != null)
                {
                    GameplayUIController.Instance.AtualizarIndicadorPacote(false, Color.gray, "");
                    GameplayUIController.Instance.AtualizarContadorEntregas(entregasConcluidas, entregasNecessarias);
                }

                // Verifica condição de vitória e exibe a Tela de Conclusão antes de ir para Results
                if (entregasConcluidas >= entregasNecessarias)
                {

                    TelemetryManager.Instance?.FinalizarESalvarSessao("phase_completed");
                    if (GameplayUIController.Instance != null){
                        GameplayUIController.Instance.MostrarTelaConclusao(entregasConcluidas);
                    }
                }
                else if (ultimoPacoteColetado != null)
                {
                    ultimoPacoteColetado.corDoPacote = (corAtualCarregada == CorSetor.Azul) ? CorSetor.Verde : CorSetor.Azul;
                    MeshRenderer renderChao = ultimoPacoteColetado.GetComponent<MeshRenderer>();
                    if (renderChao != null) renderChao.material = ObterMaterialPorCor(ultimoPacoteColetado.corDoPacote);
                    ultimoPacoteColetado.gameObject.SetActive(true);
                }
            }
        }

        private Material ObterMaterialPorCor(CorSetor cor)
        {
            if (cor == CorSetor.Verde) return matVerde;
            if (cor == CorSetor.Amarelo) return matAmarelo;
            return matAzul;
        }
    }
}
