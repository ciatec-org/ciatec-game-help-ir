using System;
using System.Collections.Generic;
using UnityEngine;

namespace HelpIR
{
    [Serializable]
    public class EventoTelemetria
    {
        public float tempoDecorrido;   // Segundos desde o início da fase
        public string timestampISO;    // Data e hora exata (UTC)
        public string event_type;      // Ex: phase_start, package_collected, intersection_reached...
        public string detalhe;         // Contexto bruto (ex: "cor_pacote:Azul", "setor_tentado:Verde")
    }

    [Serializable]
    public class AmostraContinua
    {
        public float tempoDecorrido;
        public float pos_x;
        public float pos_y;
        public float pos_z;
        public float robot_orientation; // Ângulo Y do robô (0 a 360)
        public float robot_velocity;    // Velocidade instantânea (m/s)
        public bool input_active;       // Se o jogador está pressionando algum comando agora
    }

    [Serializable]
    public class RelatorioSessaoTelemetria
    {
        public string session_id;
        public int phase_number;
        public string start_timestamp;
        public string end_timestamp;
        public List<EventoTelemetria> eventos = new List<EventoTelemetria>();
        public List<AmostraContinua> amostrasContinuas = new List<AmostraContinua>();
    }
}
