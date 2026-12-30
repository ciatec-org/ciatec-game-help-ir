# Guia de Paleta de Cores — Help-IR (RIA)

Este guia reúne todas as cores oficiais do jogo **Help-IR (RIA)** de forma simples e direta, para facilitar a criação de materiais, prefabs e telas no **Unity 6000.5.7f1 (URP 17.5.0)**.

---

## Regras de Ouro (leia antes de pintar qualquer coisa)

1. **Cor só onde importa (GP-05):** cores vivas ou pastéis ficam **apenas** nas placas, nos setores, nas caixas/pacotes, no quadro da caixa no HUD, na seta-guia e no brilho de entrega. O resto (cenário, máquinas, bloqueios, robô e menus) fica em tons neutros.
2. **Proibido usar vermelho:** nenhuma cor de setor, botão (`[Sair]`, `[Interromper sessão]`), aviso, cone ou bloqueio deve ser vermelha ou avermelhada.
3. **Sem branco puro no 3D:** evite `#FFFFFF` em grandes superfícies 3D. Use sempre tons *off-white* e cinzas claros foscos (`Smoothness <= 0.2`) para não ofuscar a visão.
4. **Sempre cor + símbolo:** todo setor tem um símbolo geométrico fixo em grafite bem escuro (`#1A212B`). Se uma cor for desligada nas configurações, ela vira cinza neutro claro (`#B8BFC7`), mas o símbolo continua lá.
5. **Pensado para brilho de 70% a 100%:** todos os contrastes foram conferidos para continuar fáceis de ler mesmo quando o cuidador abaixa o brilho para 70% (`Post Exposure = -0.5146 EV`).

> **Atenção ao código (`CorSetor`):** antes de montar os arquivos de mapa (`.txt`), confirme a ordem do enum `CorSetor`. A lista da **LAC-17** é *azul, amarelo, verde, laranja, roxo, rosa*, enquanto o enum antigo está *azul, verde, amarelo*.

---

## 1. Setores de Entrega

### Paleta Padrão (Suporte 1 e 2 — Pastéis)

| Setor | Símbolo | Cor Base (Hex) | RGB | Brilho de Acerto (pico suave) |
| --- | --- | --- | --- | --- |
| **Azul** | Círculo | `#6BB2E8` | 107, 178, 232 | `#B2D1F0` |
| **Amarelo** | Estrela | `#F7DF72` | 247, 223, 114 | `#FAEBB5` |
| **Verde** | Triângulo | `#72C99A` | 114, 201, 154 | `#B5DEC5` |
| **Laranja** | Quadrado | `#EC9A55` | 236, 154, 85 | `#F3C5AB` |
| **Roxo** | Losango | `#9A80D4` | 154, 128, 212 | `#C5BAE4` |
| **Rosa** | Hexágono | `#EBA2CD` | 235, 162, 205 | `#F2C9E0` |

**Como pintar cada setor (`SetorEntrega`):**

* **Piso interno (`rendererDoPiso`):** cor do setor (fosco).
* **Borda ao redor do piso:** `#313A46` (essencial para destacar os pastéis do chão claro).
* **Símbolo no piso:** `#1A212B`.
* **Placa de entrada (`placaDeEntrada`):** moldura `#2A323D`, fundo na cor do setor e símbolo grande em `#1A212B`.
* **Depósito (`deposito`):** base neutra `#4B5563` com borda na cor do setor.

### Variante: Paleta Restrita (cor desativada)

* **Cor substituta:** **`#B8BFC7`** (RGB `184, 191, 199`) — pico de brilho: `#DCE0E5`.
* **Onde aplicar:** em tudo que usaria aquela cor (piso do setor, placa de entrada, setas nos postes, quadro da caixa no HUD, seta-guia e brilho de entrega).

### Variante: Suporte 3 (3 setores em saturação cheia)

| Setor S3 | Símbolo | Cor Base (Hex) | RGB |
| --- | --- | --- | --- |
| **Azul S3** | Círculo | `#2E86FF` | 46, 134, 255 |
| **Amarelo S3** | Estrela | `#F7C900` | 247, 201, 0 |
| **Verde S3** | Triângulo | `#28B85C` | 40, 184, 92 |

*(O ícone continua sendo `#1A212B` em todos os três setores.)*

---

## 2. Placas e Postes

Usamos um painel escuro atrás das setas para que **até o amarelo pastel** fique bem visível.

| Parte | Cor (Hex) | RGB | Onde vai |
| --- | --- | --- | --- |
| **Haste e base do poste** | `#4B5563` | 75, 85, 99 | Corpo vertical do `Poste` |
| **Fundo da placa** | `#2A323D` | 42, 50, 61 | Painel atrás das setas |
| **Corpo da seta** | Cor do destino | Tabela 1 | Aponta o corredor (até 7 setas em 2 fileiras) |
| **Seta de retorno (Doca)** | `#F7F5F0` | 247, 245, 240 | Marfim claro para não confundir com setores |
| **Símbolo na seta** | `#1A212B` | 26, 33, 43 | Desenhado dentro de cada seta |

---

## 3. Cenário (Paredes, Chão, Teto e Máquinas)

O ambiente forma uma escada suave de cinzas claros: mais claro no alto, um pouco mais firme no chão.

| Elemento | Cor (Hex) | RGB | Dica de uso |
| --- | --- | --- | --- |
| **Teto / Céu** | `#F2F5F8` | 242, 245, 248 | Fundo liso, sem nuvens nem partículas |
| **Paredes (`Tile_Wall`)** | `#E5E9EE` | 229, 233, 238 | Branco-gelo fosco |
| **Rodapé das paredes** | `#99A5B3` | 153, 165, 179 | Faixa baixa para dar noção de profundidade |
| **Chão (`Tile_Floor`)** | `#C9D1DA` | 201, 209, 218 | Fosco, sem reflexo brilhante |
| **Rejunte do chão** | `#B3BCC7` | 179, 188, 199 | Linhas discretas marcando os blocos de 3 m |
| **Cabine das máquinas** | `#DCE1E7` | 220, 225, 231 | Enclausuramento liso |
| **Moldura da cabine** | `#7A8694` | 122, 134, 148 | Contornos, portas e janelas |
| **Máquinas internas** | `#8F9BA8` | 143, 155, 168 | Sem luzinhas LED piscando |

---

## 4. O Robô

Como a câmera fica atrás e um pouco acima do robô, a parte superior e traseira precisa ter tom mais escuro para não sumir na parede clara.

| Parte do Robô | Cor (Hex) | RGB | Por quê |
| --- | --- | --- | --- |
| **Carcaça principal** | `#F3F2EE` | 243, 242, 238 | Off-white arredondado e simpático |
| **Cúpula, ombros e costas** | `#667282` | 102, 114, 130 | Recorta bem a silhueta na câmera de 3ª pessoa |
| **Chassi, rodas e para-choque** | `#313A46` | 49, 58, 70 | Dá peso e destaque contra o chão |
| **Visor / Olhos** | `#1A212B` / `#F8FAFC` | 26, 33, 43 / 248, 250, 252 | Visível no menu, abertura e Fase 0 |
| **Anel emissivo (em repouso)** | `#DDE3E9` | 221, 227, 233 | Na entrega, brilha suavemente na cor do setor |
| **Detalhes e costuras** | `#D3CCC1` | 211, 204, 193 | Toque quente sutil sem usar cor de setor |

---

## 5. Doca, Caixas e Seta-Guia

| Elemento | Cor (Hex) | RGB | Onde vai |
| --- | --- | --- | --- |
| **Piso da doca** | `#F7F5F0` | 247, 245, 240 | Com borda `#3A434F` e ícone em `#1A212B` |
| **Base da caixa (papelão)** | `#CFC2AE` | 207, 194, 174 | Laterais neutras de papelão suave |
| **Tampa, fita e etiqueta** | Cor do setor | Tabela 1 | Bem visível atrás do robô, com símbolo `#1A212B` |
| **Seta-guia (`SetaGuia`)** | Cor do alvo | `#F7F5F0` ou setor | Sempre com contorno `#1A212B`, sem piscar |

---

## 6. Interface e Ícones

* **Símbolos dos setores e da doca:** sempre em **`#1A212B`**.
* **Ícone da caixa no HUD:** quadro na cor da caixa (com borda `#2A323D`), ícone de caixa em traço `#1A212B` e preenchimento leve `#F7F5F0`. No setor errado, ele apenas pulsa em tamanho (sem mudar de cor).
* **Contador de entregas:** caixinhas em **`#F4F6F9`** (espaço vazio opcional em `#4A5563`) sobre painel `#2A323D`.
* **Botões principais** (`[Jogar]`, `[Continuar]`, `iconeMesmaFase`): fundo **`#3D5670`**, ícone **`#F8FAFC`**.
* **Botão `iconeFaseNova` (tela `Results`):** fundo **`#2E6F6B`**, ícone **`#FFFFFF`**.
* **Botões secundários** (`[Tutorial]`, `[Configurações]`, `[Reiniciar]`, `[Sair]`): fundo **`#FFFFFF`**, borda **`#B8C3CF`**, ícone **`#1A212B`**.
* **Botão de pausa (HUD):** fundo `#2A323D`, borda `#4B5563`, ícone `#F4F6F9`. Fundo da pausa aberta: `#1A212B` com opacidade entre `0.55` e `0.65`.
* **Botões direcionais (`Btn_*`):** fundo `#F2F5F8` (opacidade `0.65`), borda `#B8C3CF`, seta `#1A212B`.
* **Painel do Mediador:** cartões `#FFFFFF` sobre fundo `#E9EDF2`; botão padrão `#3A4F66`; botão `[Interromper sessão]` em **`#6E5D46`** (bronze neutro, zero vermelho).

### Carrossel de Fases (`Image_CardFase`)

* **Fase 0 `(Treino)`:** `#5C7A8C`
* **Fase 1:** `#4B6B7D`
* **Fases 2 e 3 `Fumaça`:** `#6E7884`
* **Fases 4 e 5 `Bloqueio`:** `#5E5850` *(Texto em todos os cards: `#F8FAFC`.)*

---

## 7. Perturbações (todas estáticas, sem piscar)

### Ocultação de Placas (`OcultacaoDaPlaca`)

* **Fumaça:** `#D7DCE1` (opacidade de `50%` a `100%`), sem partículas.
* **Sujeira:** `#7D7265` (marrom-cinza neutro para não parecer laranja).
* **Placa quebrada:** `#7B848E` (totalmente sem cor).
* **Manutenção:** fundo `#D5DBE2` com ícone de ferramenta `#2A323D`.

### Bloqueios (`TrechoBloqueavel`)

* **Obra (cavalete):** listras alternadas em **`#E9ECEF`** e **`#434C59`**.
* **Reforma (caixas + cone):** caixas `#B8AEA0` com fita `#5E5850`; cone `#7D8690` com faixa `#E9ECEF`.
* **Multidão (silhuetas):** três tons neutros alternados — `#555E6B`, `#6B7280` e `#87909B`.

---

## 8. Janela de Libras e Iluminação (URP)

* **Janela de Libras (`JanelaLibras`):** borda **`#2A323D`**.
  * Se o intérprete tiver pele média/retinta e roupa escura: fundo **`#D8DDE3`**.
  * Se o intérprete tiver pele clara e roupa clara: fundo **`#333C48`**.
* **Luz Direcional:** `#FFF9F0` (branco quente suave).
* **Ambiente / Sombras:** `#D6DEE8` (sombras cinza-azuladas leves, sem cantos pretos).
* **Controle de Brilho (`BrilhoDaTela`):** no `Color Adjustments` (Volume Global), use `Post Exposure = 0.00 EV` para 100% e `-0.5146 EV` para 70%.
* **Feedback de Acerto (`BrilhoDeEntrega`):** curva suave (`EaseInOut`) da cor base até o pico de brilho da Tabela 1 e volta para a cor base, sem *Bloom* forte.