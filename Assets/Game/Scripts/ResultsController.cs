using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace HelpIR
{
    public class ResultsController : MonoBehaviour
    {
        [Header("Textos da Tela Results")]
        public TMP_Text txtInfoSessao;
        public TMP_Text txtMetricasPrincipais;

        [Header("Referência de Distância Ideal por Entrega (metros)")]
        public float distanciaIdealPorEntrega = 15f;

        void Start()
        {
            CarregarDadosReaisOuMock();
        }

        public void CarregarDadosReaisOuMock()
        {
            string caminhoArquivo = TelemetryManager.UltimoArquivoSalvo;

            if (string.IsNullOrEmpty(caminhoArquivo))
                caminhoArquivo = PlayerPrefs.GetString("UltimoArquivoTelemetria", "");

            if (!string.IsNullOrEmpty(caminhoArquivo) && File.Exists(caminhoArquivo))
            {
                string json = File.ReadAllText(caminhoArquivo);
                RelatorioSessaoTelemetria relatorio = JsonUtility.FromJson<RelatorioSessaoTelemetria>(json);
                ExibirRelatorio(relatorio, "Arquivo Local (Offline-First)");
            }
            else
            {
                // Se nenhum arquivo existir ainda (ex.: abriu direto a cena Results), carrega Mock
                CarregarDadosSimuladosMock();
            }
        }

        public void CarregarDadosSimuladosMock()
        {
            RelatorioSessaoTelemetria mock = new RelatorioSessaoTelemetria
            {
                session_id = "MOCK-" + Guid.NewGuid().ToString().Substring(0, 8),
                phase_number = 2,
                start_timestamp = DateTime.UtcNow.AddSeconds(-42).ToString("o"),
                end_timestamp = DateTime.UtcNow.ToString("o")
            };

            // Simula eventos discretos típicos de uma partida
            mock.eventos.Add(new EventoTelemetria { tempoDecorrido = 0.0f, event_type = "phase_start", detalhe = "fase:2" });
            mock.eventos.Add(new EventoTelemetria { tempoDecorrido = 3.2f, event_type = "package_collected", detalhe = "cor_pacote:Azul" });
            mock.eventos.Add(new EventoTelemetria { tempoDecorrido = 8.5f, event_type = "intersection_reached", detalhe = "Intersecao_01" });
            mock.eventos.Add(new EventoTelemetria { tempoDecorrido = 9.9f, event_type = "direction_chosen", detalhe = "Intersecao_01|lado:Esquerda|latencia:1.40s" });
            mock.eventos.Add(new EventoTelemetria { tempoDecorrido = 15.1f, event_type = "delivery_completed", detalhe = "total_entregas:1" });
            mock.eventos.Add(new EventoTelemetria { tempoDecorrido = 22.0f, event_type = "intersection_reached", detalhe = "Intersecao_01" });
            mock.eventos.Add(new EventoTelemetria { tempoDecorrido = 24.1f, event_type = "direction_chosen", detalhe = "Intersecao_01|lado:Direita|latencia:2.10s" });
            mock.eventos.Add(new EventoTelemetria { tempoDecorrido = 31.4f, event_type = "delivery_completed", detalhe = "total_entregas:2" });
            mock.eventos.Add(new EventoTelemetria { tempoDecorrido = 31.5f, event_type = "phase_completed", detalhe = "" });

            // Simula amostras contínuas de movimento (x, y, z e velocidade)
            for (int i = 0; i <= 30; i++)
            {
                float t = i * 1.0f;
                mock.amostrasContinuas.Add(new AmostraContinua
                {
                    tempoDecorrido = t,
                    pos_x = Mathf.Sin(i * 0.2f) * 3f,
                    pos_y = 1f,
                    pos_z = i * 1.1f,
                    robot_orientation = (i * 12f) % 360f,
                    robot_velocity = 2.8f + Mathf.Sin(i * 0.5f) * 0.3f,
                    input_active = true
                });
            }

            ExibirRelatorio(mock, "Simulação Offline (Mock)");
        }

        private void ExibirRelatorio(RelatorioSessaoTelemetria dados, string origemDados)
        {
            if (dados == null) return;

            // 1. Contagem de entregas e backtracks
            int entregasConcluidas = 0;
            int totalBacktracks = 0;
            List<float> latencias = new List<float>();

            foreach (EventoTelemetria ev in dados.eventos)
            {
                if (ev.event_type == "delivery_completed")
                    entregasConcluidas++;
                else if (ev.event_type == "backtrack_detected")
                    totalBacktracks++;
                else if (ev.event_type == "direction_chosen")
                {
                    float lat = ExtrairLatenciaDoDetalhe(ev.detalhe);
                    if (lat >= 0f) latencias.Add(lat);
                }
            }

            // Cálculo da Latência Angular Média nas Intersecções
            float latenciaMedia = 0f;
            if (latencias.Count > 0)
            {
                float soma = 0f;
                foreach (float l in latencias) soma += l;
                latenciaMedia = soma / latencias.Count;
            }

            // 2. Cálculo da Distância Percorrida e Eficiência da Rota
            float distanciaPercorrida = 0f;
            for (int i = 1; i < dados.amostrasContinuas.Count; i++)
            {
                AmostraContinua p1 = dados.amostrasContinuas[i - 1];
                AmostraContinua p2 = dados.amostrasContinuas[i];
                Vector3 v1 = new Vector3(p1.pos_x, p1.pos_y, p1.pos_z);
                Vector3 v2 = new Vector3(p2.pos_x, p2.pos_y, p2.pos_z);
                distanciaPercorrida += Vector3.Distance(v1, v2);
            }

            float distanciaIdealTotal = Mathf.Max(1, entregasConcluidas) * distanciaIdealPorEntrega;
            float eficienciaRota = (distanciaPercorrida > 0.1f)
                ? Mathf.Clamp((distanciaIdealTotal / distanciaPercorrida) * 100f, 0f, 100f)
                : 100f;

            // 3. Cálculo da Suavidade da Trajetória (baseada na variação de velocidade/aceleração)
            float somaVariacaoVelocidade = 0f;
            int comparacoes = 0;
            for (int i = 1; i < dados.amostrasContinuas.Count; i++)
            {
                float dv = Mathf.Abs(dados.amostrasContinuas[i].robot_velocity - dados.amostrasContinuas[i - 1].robot_velocity);
                somaVariacaoVelocidade += dv;
                comparacoes++;
            }

            float variacaoMedia = (comparacoes > 0) ? (somaVariacaoVelocidade / comparacoes) : 0f;
            // Converte a estabilidade em um índice percentual (quanto menor a variação brusca, maior a suavidade)
            float suavidadeTrajetoria = Mathf.Clamp(100f - (variacaoMedia * 40f), 0f, 100f);

            // Atualiza os textos na interface da criança (apenas fase e entregas; métricas ficam no arquivo)
            if (txtInfoSessao != null)
                txtInfoSessao.text = $"Fase {dados.phase_number}";

            if (txtMetricasPrincipais != null)
            {
                txtMetricasPrincipais.text = $"• <b>Entregas Realizadas:</b> {entregasConcluidas}";
            }

            Debug.Log($"[Results] Origem: {origemDados} | Entregas: {entregasConcluidas} | Latência: {latenciaMedia:F2}s | Eficiência: {eficienciaRota:F1}% ({distanciaPercorrida:F1}m) | Suavidade: {suavidadeTrajetoria:F1}% | Backtracks: {totalBacktracks}");
        }

        private float ExtrairLatenciaDoDetalhe(string detalhe)
        {
            // Procura o trecho "latencia:1.40s" gravado pelo PontoIntersecao
            if (string.IsNullOrEmpty(detalhe) || !detalhe.Contains("latencia:")) return -1f;

            string[] partes = detalhe.Split('|');
            foreach (string parte in partes)
            {
                if (parte.StartsWith("latencia:"))
                {
                    string valorStr = parte.Replace("latencia:", "").Replace("s", "").Trim().Replace(',', '.');
                    if (float.TryParse(valorStr, NumberStyles.Float, CultureInfo.InvariantCulture, out float resultado))
                        return resultado;
                }
            }
            return -1f;
        }

        // --- Botões de Navegação ---

        public void VoltarParaGameplay()
        {
            SceneManager.LoadScene("Gameplay");
        }

        public void VoltarParaMenu()
        {
            SceneManager.LoadScene("Menu");
        }
    }
}
