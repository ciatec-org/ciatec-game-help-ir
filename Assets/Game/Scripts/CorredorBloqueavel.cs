using UnityEngine;

namespace HelpIR
{
    public class CorredorBloqueavel : MonoBehaviour
    {
        [Header("Propriedade do Tile (blockable)")]
        [Tooltip("Desmarque em corredores principais para nunca trancar a única rota até o setor.")]
        public bool blockable = true;

        public void DefinirBloqueio(bool bloqueado)
        {
            // Garante a regra do projeto: se não for blockable, nunca fecha o caminho
            if (!blockable)
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(bloqueado);
        }
    }
}
