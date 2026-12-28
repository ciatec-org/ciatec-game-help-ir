using UnityEngine;

namespace HelpIR
{
    [RequireComponent(typeof(Collider))]
    public class AreaDoca : MonoBehaviour
    {
        void Reset()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
                col.isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<RoboController>() != null)
                TelemetryManager.Instance?.DefinirRoboNaDoca(true);
        }

        void OnTriggerStay(Collider other)
        {
            if (other.GetComponent<RoboController>() != null)
                TelemetryManager.Instance?.DefinirRoboNaDoca(true);
        }

        void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<RoboController>() != null)
                TelemetryManager.Instance?.DefinirRoboNaDoca(false);
        }
    }
}
