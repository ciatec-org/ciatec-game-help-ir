using UnityEngine;

public class PontoIntersecao : MonoBehaviour
{
    public string idIntersecao = "Intersecao_01";
    private bool aguardandoEscolha = false;
    private float tempoEntrada;
    private float anguloInicial;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<RoboController>() != null && !aguardandoEscolha)
        {
            aguardandoEscolha = true;
            tempoEntrada = Time.time;
            anguloInicial = other.transform.eulerAngles.y;

            TelemetryManager.Instance?.RegistrarEvento("intersection_reached", idIntersecao);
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
                $"{idIntersecao}|lado:{lado}|latencia:{latencia:F2}s"
            );
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<RoboController>() != null)
            aguardandoEscolha = false;
    }
}