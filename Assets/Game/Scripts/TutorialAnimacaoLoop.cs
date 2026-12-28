using UnityEngine;

namespace HelpIR
{
    public class TutorialAnimacaoLoop : MonoBehaviour
    {
        [Header("Arraste os ícones na ordem da demonstração")]
        public RectTransform[] passosVisuais;
        public float duracaoCadaPasso = 1.1f;

        void Update()
        {
            if (passosVisuais == null || passosVisuais.Length == 0) return;

            // Calcula em loop qual ícone está em destaque no momento
            int passoAtual = Mathf.FloorToInt(Time.time / duracaoCadaPasso) % passosVisuais.Length;

            for (int i = 0; i < passosVisuais.Length; i++)
            {
                if (passosVisuais[i] == null) continue;

                // Aumenta suavemente o ícone ativo e mantém os outros no tamanho normal
                Vector3 escalaAlvo = (i == passoAtual) ? Vector3.one * 1.25f : Vector3.one * 0.9f;
                passosVisuais[i].localScale = Vector3.Lerp(
                    passosVisuais[i].localScale,
                    escalaAlvo,
                    Time.deltaTime * 6f
                );
            }
        }
    }
}
