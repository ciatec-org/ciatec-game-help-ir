---

document_type: color_palette_specification project: Help-IR (Helper Industrial Robot) / RIA (Robô Industrial Auxiliar) organization: CIATec engine: Unity 6000.5.7f1 (URP 17.5.0, Linear Color Space) target_platform: PC (Windows, 1920x1080, 16:9) audience_primary: Children with ASD (Levels 1 & 2; Level 3 anchoring) optimized_for: LLM/AI consumption (Gemini), automated code generation, and Unity asset setup constraints_summary:

* zero_red_policy: true
* color_restricted_to_targets: true # GP-05: colors only on signs, sectors, and boxes
* dual_coding: color + geometric symbol # LAC-17
* brightness_range_linear: \[0.70, 1.00\] # Post Exposure: -0.5146 EV to 0.00 EV
* static_perturbations: true # no particles, no flashing, no alarms

---

# Help-IR (RIA) — Especificação de Paleta de Cores (AI-Ready)

> **Instrução para a IA (Gemini):** Este documento é a **fonte única de verdade** para todas as cores do projeto Unity **Help-IR (RIA)**. Ao gerar scripts C#, `ScriptableObject` (`PaletaDeSetores`), materiais URP, shaders, prefabs ou UI (Canvas/TextMeshPro), **siga estritamente os códigos Hex/RGB, as regras de contraste e a política de "zero vermelho"** abaixo. Nunca invente cores saturadas para cenário, robô, UI de erro ou bloqueios.

---

## 1. Regras Globais Invioláveis (Hard Constraints)

1. **GP-05 (Cor restrita aos alvos):** Cores cromáticas só aparecem em **placas (`ControladorPlacas`)**, **setores (`SetorEntrega`)**, **caixas/pacotes (`PacoteColetavel`, `PacoteCarregadoVisual`)**, **quadro da caixa no HUD (`HudDaFase`)**, **`SetaGuia`** e **`BrilhoDeEntrega`**. Todo o resto (paredes, chão, teto, máquinas, cabines, postes, robô, bloqueios, menus) deve permanecer neutro ou de baixíssima cromaticidade.
2. **Política Zero Vermelho:** Nenhum setor, ícone, botão (`[Sair]`, `[Interromper sessão]`), aviso, cone ou bloqueio pode usar vermelho ou tons próximos de `#D93025`.
3. **Fundo Neutro / Sem Ofuscamento:** Nunca use `#FFFFFF` puro em grandes superfícies 3D. Use *off-white* e cinzas claros neutros foscos (`Smoothness <= 0.2`).
4. **Dupla Codificação Obrigatória (LAC-17):** Cada setor é sempre identificado por **cor + símbolo geométrico**. Quando uma cor é removida na paleta restrita (`dropdownPaleta`), ela é substituída por **`#B8BFC7`** (cinza neutro claro) em todos os elementos correspondentes, mantendo o símbolo em **`#1A212B`**.
5. **Tolerância a Brilho Reduzido (70% Linear):** O slider `BrilhoDaTela` controla `Color Adjustments -> Post Exposure` de `0.00 EV` (100%) até `-0.5146 EV` (70% linear, $\log_2(0.7)$). Todos os contrastes críticos listados abaixo foram validados para manter leitura em 70%.
6. **Alerta de Enum `CorSetor`:** O código legado (`T-02.2.2`) tem `azul, verde, amarelo`. A especificação `LAC-17` lista `azul, amarelo, verde, laranja, roxo, rosa`. Como o `LeitorDeMapa` (`T-03.1.5`) lê dígitos `1`–`6` na ordem do enum, **sempre confirme a ordem exata do `CorSetor`** antes de mapear índices de paleta ou arquivos `.txt` de mapa.

---

## 2. Tokens de Cor Estruturados (Machine-Readable JSON)

```json
{
  "ink_and_frames": {
    "icon_dark": "#1A212B",
    "plate_background": "#2A323D",
    "structural_border": "#313A46",
    "post_body": "#4B5563",
    "ui_white": "#FFFFFF",
    "ui_text_on_dark": "#F8FAFC",
    "ui_counter_box": "#F4F6F9",
    "ui_counter_empty": "#4A5563",
    "ui_primary_button": "#3D5670",
    "ui_new_phase_button": "#2E6F6B",
    "ui_mediator_action": "#3A4F66",
    "ui_mediator_interrupt": "#6E5D46",
    "ui_border_subtle": "#B8C3CF",
    "ui_card_bg": "#E9EDF2"
  },
  "sectors_default_pastel": {
    "azul":    { "symbol": "circle",   "hex": "#6BB2E8", "peak_emission": "#B2D1F0" },
    "amarelo": { "symbol": "star",     "hex": "#F7DF72", "peak_emission": "#FAEBB5" },
    "verde":   { "symbol": "triangle", "hex": "#72C99A", "peak_emission": "#B5DEC5" },
    "laranja": { "symbol": "square",   "hex": "#EC9A55", "peak_emission": "#F3C5AB" },
    "roxo":    { "symbol": "diamond",  "hex": "#9A80D4", "peak_emission": "#C5BAE4" },
    "rosa":    { "symbol": "hexagon",  "hex": "#EBA2CD", "peak_emission": "#F2C9E0" }
  },
  "sectors_restricted_fallback": {
    "removed_color": { "hex": "#B8BFC7", "peak_emission": "#DCE0E5" }
  },
  "sectors_support_3_saturated": {
    "azul":    { "symbol": "circle",   "hex": "#2E86FF" },
    "amarelo": { "symbol": "star",     "hex": "#F7C900" },
    "verde":   { "symbol": "triangle", "hex": "#28B85C" }
  },
  "dock_and_packages": {
    "dock_floor": "#F7F5F0",
    "dock_border": "#3A434F",
    "package_cardboard": "#CFC2AE"
  },
  "environment": {
    "sky_ceiling": "#F2F5F8",
    "wall": "#E5E9EE",
    "wall_baseboard": "#99A5B3",
    "floor": "#C9D1DA",
    "floor_grout": "#B3BCC7",
    "machine_cabin": "#DCE1E7",
    "machine_frame": "#7A8694",
    "machine_body": "#8F9BA8"
  },
  "robot": {
    "shell_main": "#F3F2EE",
    "dome_shoulders_back": "#667282",
    "chassis_wheels_bumper": "#313A46",
    "visor_screen": "#1A212B",
    "visor_eyes": "#F8FAFC",
    "emissive_ring_idle": "#DDE3E9",
    "trim_details": "#D3CCC1"
  },
  "perturbations": {
    "smoke_overlay": "#D7DCE1",
    "dirt": "#7D7265",
    "broken_sign": "#7B848E",
    "maintenance_bg": "#D5DBE2",
    "maintenance_icon": "#2A323D",
    "barrier_stripe_light": "#E9ECEF",
    "barrier_stripe_dark": "#434C59",
    "renovation_box": "#B8AEA0",
    "renovation_tape": "#5E5850",
    "renovation_cone": "#7D8690",
    "crowd_silhouettes": ["#555E6B", "#6B7280", "#87909B"]
  },
  "level_carousel_cards": {
    "fase_0_treino": "#5C7A8C",
    "fase_1_padrao": "#4B6B7D",
    "fases_2_3_fumaca": "#6E7884",
    "fases_4_5_bloqueio": "#5E5850"
  },
  "libras_window": {
    "border": "#2A323D",
    "bg_for_dark_medium_skin": "#D8DDE3",
    "bg_for_light_skin": "#333C48"
  },
  "lighting_urp": {
    "directional_light": "#FFF9F0",
    "ambient_shadow": "#D6DEE8"
  }
}
```

---

## 3. Especificação Detalhada por Componente

### 3.1 Setores (`PaletaDeSetores` e `SetorEntrega`)

#### Paleta Padrão (Suporte 1 e 2 — Pastéis)

| Setor | Símbolo | Hex | RGB (0–255) | Contraste vs Placa `#2A323D` (100% / 70%) | Contraste vs Ícone `#1A212B` (100% / 70%) | Contraste vs Chão `#C9D1DA` | $\Delta E_{76}$ vs Vermelho `#D93025` |
| --- | --- | --- | --- | --- | --- | --- | --- |
| **Azul** | Círculo | `#6BB2E8` | `107, 178, 232` | `5.65:1` / `4.66:1` | `7.06:1` / `5.51:1` | `1.49:1` | `110.0` |
| **Amarelo** | Estrela | `#F7DF72` | `247, 223, 114` | `9.71:1` / `7.89:1` | `12.15:1` / `9.34:1` | `1.16:1` | `80.0` |
| **Verde** | Triângulo | `#72C99A` | `114, 201, 154` | `6.50:1` / `5.34:1` | `8.13:1` / `6.32:1` | `1.29:1` | `108.6` |
| **Laranja** | Quadrado | `#EC9A55` | `236, 154, 85` | `5.75:1` / `4.76:1` | `7.19:1` / `5.63:1` | `1.46:1` | `45.1` |
| **Roxo** | Losango | `#9A80D4` | `154, 128, 212` | `3.95:1` / `3.33:1` | `4.95:1` / `3.95:1` | `2.12:1` | `94.8` |
| **Rosa** | Hexágono | `#EBA2CD` | `235, 162, 205` | `6.52:1` / `5.40:1` | `8.16:1` / `6.39:1` | `1.29:1` | `70.9` |

* **Mapeamento no prefab `SetorEntrega`:**
  * `rendererDoPiso` (área interna): cor do setor (material fosco).
  * **Moldura/borda no piso:** `#313A46` (essencial porque os pastéis têm baixo contraste direto contra `#C9D1DA`; a borda tem **`7.46:1`** vs chão).
  * **Símbolo pintado no piso:** `#1A212B`.
  * `placaDeEntrada`: moldura `#2A323D`, fundo na cor do setor, símbolo grande em `#1A212B`.
  * `deposito`: base neutra `#4B5563` com friso na cor do setor.
* **Notas de daltonismo (Machado 2009):** sob dicromacia, pares como Azul–Roxo (Deuteranopia $\Delta E = 10.0$), Azul–Verde (Tritanopia $\Delta E = 11.4$) e Azul–Rosa (Protanopia $\Delta E = 14.9$) ficam próximos. **Nunca omita o símbolo geométrico.**

#### Variante Paleta Restrita (`dropdownPaleta`)

* **Cor substituta:** **`#B8BFC7`** (`184, 191, 199`).
  * Contraste vs placa `#2A323D`: `6.98:1` (`5.76:1` em 70%).
  * Contraste vs ícone `#1A212B`: `8.73:1` (`6.82:1` em 70%).
  * $\Delta E_{76}$ mínimo para qualquer pastel: `30.5`; para Doca `#F7F5F0`: `20.9`.
  * Aplicar **simultaneamente** em: piso do setor, placa de entrada, setas dos postes, quadro da caixa no HUD, `SetaGuia` e `BrilhoDeEntrega`.

#### Variante Suporte 3 (3 setores em saturação cheia)

| Setor S3 | Símbolo | Hex | RGB (0–255) | Contraste vs Placa `#2A323D` (100% / 70%) | Contraste vs Ícone `#1A212B` (100% / 70%) | $\Delta E_{76}$ vs Vermelho |
| --- | --- | --- | --- | --- | --- | --- |
| **Azul S3** | Círculo | `#2E86FF` | `46, 134, 255` | `3.68:1` / `3.14:1` | `4.61:1` / `3.72:1` | `124.1` |
| **Amarelo S3** | Estrela | `#F7C900` | `247, 201, 0` | `8.21:1` / `6.70:1` | `10.27:1` / `7.92:1` | `79.4` |
| **Verde S3** | Triângulo | `#28B85C` | `40, 184, 92` | `4.99:1` / `4.18:1` | `6.25:1` / `4.95:1` | `122.2` |

---

### 3.2 Placas e Postes (`Poste` e `ControladorPlacas`)

| Elemento | Hex | RGB (0–255) | Aplicação |
| --- | --- | --- | --- |
| Haste / base do poste | `#4B5563` | `75, 85, 99` | Estrutura vertical (`6.20:1` vs parede `#E5E9EE`) |
| Painel traseiro (`fundo`) | `#2A323D` | `42, 50, 61` | Suporte das setas (`10.62:1` vs parede; `8.62:1` em 70%) |
| Seta (`seta`) | Cor do destino | Seção 3.1 | Até 7 destinos em 2 fileiras; **Doca** = `#F7F5F0` (`11.88:1` vs placa) |
| Símbolo (`simbolo`) | `#1A212B` | `26, 33, 43` | Centralizado na seta (`4.95:1` a `14.87:1`) |

---

### 3.3 Paredes, Chão e Teto/Céu (`Tile_Wall`, `Tile_Floor`, Sky)

| Elemento | Hex | RGB (0–255) | Notas Técnicas |
| --- | --- | --- | --- |
| Teto / Céu (Sky) | `#F2F5F8` | `242, 245, 248` | Cor lisa estática, sem nuvens ou partículas |
| Paredes (`Tile_Wall`) | `#E5E9EE` | `229, 233, 238` | Branco-gelo fosco (`Smoothness <= 0.2`) |
| Rodapé | `#99A5B3` | `153, 165, 179` | Ancora o encontro parede–chão (`2.05:1` vs parede; `1.62:1` vs chão) |
| Chão (`Tile_Floor`) | `#C9D1DA` | `201, 209, 218` | Fosco, sem reflexo especular para não lavar setores |
| Rejunte (tiles de 3 m) | `#B3BCC7` | `179, 188, 199` | Grade sutil (`1.25:1` vs chão) para percepção de velocidade |

---

### 3.4 O Robô (`Robo`, câmera 3ª pessoa em `(0, 1, -0.5)`, FOV vertical 60°)

| Parte | Hex | RGB (0–255) | Motivo / Contraste |
| --- | --- | --- | --- |
| Carcaça principal | `#F3F2EE` | `243, 242, 238` | Off-white cerâmico amigável (precisa da cúpula escura para recortar da parede) |
| Cúpula / ombros / costas | `#667282` | `102, 114, 130` | Área mais visível em 3ª pessoa (`4.01:1` vs parede; `3.17:1` vs chão) |
| Chassi / rodas / para-choque | `#313A46` | `49, 58, 70` | Base firme (`9.44:1` vs parede; `7.46:1` vs chão) |
| Visor frontal / olhos | `#1A212B` / `#F8FAFC` | `26, 33, 43` / `248, 250, 252` | Visível no menu, abertura e Fase 0 |
| Anel emissivo (`BrilhoDeEntrega`) | `#DDE3E9` *(repouso)* | `221, 227, 233` | No acerto, interpola suavemente até a cor de pico do setor |
| Frisos / detalhes | `#D3CCC1` | `211, 204, 193` | Toque quente discreto sem entrar na gama dos setores |

---

### 3.5 Ícones e UI

* **6 símbolos de setor:** forma sólida em `#1A212B` sobre a cor do setor (ou `#B8BFC7` se restrito).
* **Ícone da Doca:** `#1A212B` sobre `#F7F5F0` (borda `#3A434F`).
* **Caixa no HUD (`HudDaFase`):** quadro na cor da caixa/setor (borda `#2A323D`), ícone de caixa em traço `#1A212B` com leve preenchimento `#F7F5F0`. No setor errado, **pulsa em escala sem mudar de cor**.
* **Contador de entregas (`prefabCaixinha`):** caixinha `#F4F6F9` (slot vazio opcional `#4A5563`) sobre painel `#2A323D`.
* **Botões primários (`[Jogar]`, `[Continuar]`, `iconeMesmaFase`):** fundo `#3D5670`, ícone `#F8FAFC` (`7.26:1`).
* **Botão `iconeFaseNova` (`Results`):** fundo `#2E6F6B`, ícone `#FFFFFF` (`5.83:1`).
* **Botões secundários (`[Tutorial]`, `[Configurações]`, `[Reiniciar]`, `[Sair]`):** fundo `#FFFFFF`, borda `#B8C3CF`, ícone `#1A212B` (`16.20:1`). **`[Sair]` nunca é vermelho.**
* **Botão de Pausa no HUD:** fundo `#2A323D`, borda `#4B5563`, ícone `#F4F6F9`. Overlay de pausa: `#1A212B` com alfa `0.55`–`0.65`.
* **Controles direcionais (`Btn_*`):** fundo `#F2F5F8` (alfa `0.65`), borda `#B8C3CF`, seta `#1A212B`.
* **Painel do Mediador:** cartões `#FFFFFF` sobre `#E9EDF2`; ação padrão `#3A4F66` (`8.43:1`); `[Interromper sessão]` em `#6E5D46` (`6.33:1`, zero vermelho).

---

### 3.6 Paletas Complementares (Doca, Perturbações, Carrossel, Libras e Luz)

* **Doca e Pacote:** piso `#F7F5F0` (borda `#3A434F`); corpo de papelão da caixa `#CFC2AE`; tampa, fitas laterais e etiqueta traseira na cor do setor + símbolo `#1A212B`.
* **`SetaGuia`:** cor do alvo (`#F7F5F0` para doca ou cor do setor/restrita) com contorno `#1A212B`; estática, sem piscar nem partículas.
* **Máquinas / cabines (`Tile_Machine`):** cabine `#DCE1E7`, moldura `#7A8694`, máquinas internas `#8F9BA8`.
* **Ocultação de placas (`OcultacaoDaPlaca`, estáticas):** fumaça `#D7DCE1` (alfa `0.50`–`1.00`), sujeira `#7D7265`, placa quebrada `#7B848E`, manutenção fundo `#D5DBE2` + ícone `#2A323D`.
* **Bloqueios (`TrechoBloqueavel`, estáticos, zero vermelho/laranja/amarelo):** obra listras `#E9ECEF` / `#434C59`; reforma caixas `#B8AEA0` + fita `#5E5850` e cone `#7D8690` + faixa `#E9ECEF`; multidão silhuetas `#555E6B`, `#6B7280`, `#87909B`.
* **Carrossel (`Image_CardFase.prefab`, texto `#F8FAFC`):** Fase 0 `(Treino)` `#5C7A8C` (`4.35:1`), Fase 1 `#4B6B7D` (`5.43:1`), Fases 2–3 `Fumaça` `#6E7884` (`4.29:1`), Fases 4–5 `Bloqueio` `#5E5850` (`6.72:1`).
* **`BrilhoDeEntrega`:** emissão interpolada suavemente (`EaseInOut`) de `0%` → `+35%` de branco linear sobre a cor do setor (`peak_emission` no JSON) → `0%`. Sem *Bloom* alto.
* **`JanelaLibras`:** borda `#2A323D`; fundo `#D8DDE3` (pele média/retinta e roupa escura) ou `#333C48` (pele clara e roupa clara).
* **Iluminação URP (`Linear`):** Directional Light `#FFF9F0`, ambiente/sombras `#D6DEE8`, `Post Exposure` de `0.00 EV` (100%) a `-0.5146 EV` (70%).