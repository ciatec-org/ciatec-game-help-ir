using UnityEngine;

namespace HelpIR
{
    public class PlacaSinalizacao : MonoBehaviour
    {
        [Header("Configuração da Placa (sign_slot)")]
        public bool smokeEligible = true; // Define se esta placa pode receber fumaça
        public GameObject objetoVisualFumaca;

        public bool FumacaAtiva { get; private set; }

        public void AplicarConfiguracaoFumaca(bool ativarFumaca, float densidade)
        {
            if (objetoVisualFumaca == null)
            {
                FumacaAtiva = false;
                return;
            }

            // Só ativa a fumaça se a fase tiver fumaça E esta placa for elegível
            bool mostrar = ativarFumaca && smokeEligible && densidade > 0.01f;
            FumacaAtiva = mostrar;
            objetoVisualFumaca.SetActive(mostrar);

            if (mostrar)
            {
                // Ajusta o tamanho e a transparência da fumaça conforme a densidade (0 a 1)
                float escala = Mathf.Lerp(0.8f, 1.6f, densidade);
                objetoVisualFumaca.transform.localScale = new Vector3(escala, escala, 0.3f);

                MeshRenderer render = objetoVisualFumaca.GetComponent<MeshRenderer>();
                if (render != null && render.material != null)
                {
                    Color cor = render.material.color;
                    cor.a = Mathf.Lerp(0.35f, 0.92f, densidade);
                    render.material.color = cor;
                }
            }
        }
    }
}
