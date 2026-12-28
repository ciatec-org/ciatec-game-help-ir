using System.Globalization;
using UnityEngine;

namespace HelpIR
{
    public class PontoIntersecao : MonoBehaviour
    {
        public string idIntersecao = "Intersecao_01";
        [Header("Detecção de Fumaça na Área do Cruzamento")]
        public float raioDeteccaoFumaca = 4.5f;
        public float cooldownFumaca = 4f;

        private bool aguardandoEscolha = false;
        private float tempoEntrada;
        private float anguloInicial;
        private float ultimoRegistroFumaca = -10f;
        private PlacaSinalizacao[] placasNaCena;

        void Start()
        {
            placasNaCena = FindObjectsByType<PlacaSinalizacao>(FindObjectsInactive.Include);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<RoboController>() == null) return;

            if (!aguardandoEscolha)
            {
                aguardandoEscolha = true;
                tempoEntrada = Time.time;
                anguloInicial = other.transform.eulerAngles.y;

                TelemetryManager.Instance?.RegistrarEvento("intersection_reached", idIntersecao);
            }

            VerificarFumacaNoCruzamento();
        }

        private void VerificarFumacaNoCruzamento()
        {
            if (Time.time - ultimoRegistroFumaca < cooldownFumaca || placasNaCena == null) return;

            Vector2 centroCruzamentoXZ = new Vector2(transform.position.x, transform.position.z);

            foreach (PlacaSinalizacao placa in placasNaCena)
            {
                if (placa == null || !placa.FumacaAtiva) continue;

                Vector2 posPlacaXZ = new Vector2(placa.transform.position.x, placa.transform.position.z);
                if (Vector2.Distance(centroCruzamentoXZ, posPlacaXZ) <= raioDeteccaoFumaca)
                {
                    ultimoRegistroFumaca = Time.time;
                    TelemetryManager.Instance?.RegistrarEvento("sign_occluded_encountered", $"{idIntersecao}|{placa.name}");
                    break;
                }
            }
        }

        void OnTriggerStay(Collider other)
        {
            if (!aguardandoEscolha || other.GetComponent<RoboController>() == null) return;

            // Detecta quando o robô girou pelo menos 25 graus para escolher um lado
            float diferencaAngular = Mathf.DeltaAngle(anguloInicial, other.transform.eulerAngles.y);
            if (Mathf.Abs(diferencaAngular) >= 25f)
            {
                aguardandoEscolha = false;
                float latencia = Time.time - tempoEntrada;
                string lado = (diferencaAngular < 0) ? "Esquerda" : "Direita";

                TelemetryManager.Instance?.RegistrarEvento(
                    "direction_chosen",
                    $"{idIntersecao}|lado:{lado}|latencia:{latencia.ToString("F2", CultureInfo.InvariantCulture)}s"
                );
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<RoboController>() != null)
                aguardandoEscolha = false;
        }
    }
}
