using UnityEngine;

namespace HelpIR
{
    public class DetectorObstaculoTelemetria : MonoBehaviour
    {
        public enum TipoObstaculo { FumacaNaPlaca, CorredorBloqueado }
        public TipoObstaculo tipo = TipoObstaculo.CorredorBloqueado;
        public string identificador = "Obstaculo_01";

        private float ultimoRegistro = -10f;

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<RoboController>() == null) return;
            if (Time.time - ultimoRegistro < 4f) return; // Evita registros repetidos seguidos

            ultimoRegistro = Time.time;
            string nomeEvento = (tipo == TipoObstaculo.FumacaNaPlaca)
                ? "sign_occluded_encountered"
                : "corridor_blocked_encountered";

            TelemetryManager.Instance?.RegistrarEvento(nomeEvento, identificador);
        }
    }
}
