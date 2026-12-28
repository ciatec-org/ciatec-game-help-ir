using System.Collections.Generic;
using UnityEngine;

namespace HelpIR
{
    public class PerturbacoesManager : MonoBehaviour
    {
        [Header("Referência opcional caso o Tutorial esteja na cena")]
        public GameObject painelTutorialVisual;

        void Start()
        {
            FaseDataSO fase = (GameManager.Instance != null)
                ? GameManager.Instance.faseAtualSelecionada
                : null;

            // 1. Verifica se é a Fase 0 (Tutorial)
            bool ehTutorial = (fase != null && fase.ehTutorial);
            if (painelTutorialVisual != null)
            {
                painelTutorialVisual.SetActive(ehTutorial);
            }

            // 2. Define parâmetros de perturbação (na Fase 0 são sempre desligados)
            bool ativarFumaca = !ehTutorial && fase != null && fase.temFumacaNasPlacas;
            float densidade = ativarFumaca ? fase.densidadeFumaca : 0f;

            bool ativarBloqueios = !ehTutorial && fase != null && fase.temCorredoresBloqueados;
            int qtdBloqueios = ativarBloqueios ? fase.quantidadeBloqueios : 0;

            // 3. Aplica fumaça em todas as placas da cena
            PlacaSinalizacao[] todasPlacas = FindObjectsByType<PlacaSinalizacao>(FindObjectsInactive.Include);
            foreach (PlacaSinalizacao placa in todasPlacas)
            {
                placa.AplicarConfiguracaoFumaca(ativarFumaca, densidade);
            }

            // 4. Sorteia quais corredores elegíveis (blockable) serão fechados
            AplicarBloqueiosDinamicos(qtdBloqueios);
        }

        private void AplicarBloqueiosDinamicos(int quantidadeParaFechar)
        {
            CorredorBloqueavel[] todosBloqueios = FindObjectsByType<CorredorBloqueavel>(FindObjectsInactive.Include);
            List<CorredorBloqueavel> elegiveis = new List<CorredorBloqueavel>();

            foreach (CorredorBloqueavel b in todosBloqueios)
            {
                b.DefinirBloqueio(false); // Começa tudo aberto
                if (b.blockable)
                {
                    elegiveis.Add(b);
                }
            }

            // Embaralha a lista de bloqueios elegíveis e ativa apenas a quantidade da fase
            for (int i = 0; i < elegiveis.Count; i++)
            {
                int indiceAleatorio = Random.Range(i, elegiveis.Count);
                CorredorBloqueavel temp = elegiveis[i];
                elegiveis[i] = elegiveis[indiceAleatorio];
                elegiveis[indiceAleatorio] = temp;
            }

            int limite = Mathf.Min(quantidadeParaFechar, elegiveis.Count);
            for (int i = 0; i < limite; i++)
            {
                elegiveis[i].DefinirBloqueio(true);
            }
        }
    }
}
