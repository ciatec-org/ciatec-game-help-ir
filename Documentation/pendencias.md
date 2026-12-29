# Pendências do Projeto — HelpIR

Registro centralizado de tudo que ainda falta para concluir as tasks já iniciadas/integradas na branch `develop`.
> **Regra:** daqui em diante, qualquer pendência identificada em novas tasks deve ser registrada neste arquivo.

Última auditoria: `develop` em `e46845f` (mais alterações locais em andamento da `T-01.2.1`).

---

## Resumo por Task (EP-01)

| Task | Status geral | Principais pendências |
| --- | --- | --- |
| **T-01.1.1** (asmdefs, namespace `HelpIR`, renomeações e teste EditMode) | Quase concluída | Referência ao `Agentes.Runtime` (assembly ainda inexistente) |
| **T-01.1.2** (PR `fase0` → `develop`, Canvas Scaler 1920×1080 e build Windows) | Parcialmente concluída | Build de Windows fora do repositório, teste em PC sem Unity e validação visual |
| **T-01.1.3** (cenas no Build Settings) | Concluída | — |
| **T-01.2.1** (botões do Menu no `Awake`, ícones grandes e sem texto) | Em andamento (local, sem commit) | Artes/ícones dos 4 botões, remoção dos textos, revisão visual e commit/PR |
| **T-01.2.2** (métodos do `MenuPrincipalController`) | Concluída | — |
| **T-01.2.3** (carrossel de fases `LevelSliderController`) | Concluída | — (pequena revisão de texto/typo no botão `"Anteior"` do seletor) |

---

## Detalhamento das Pendências

### 1. T-01.1.1 — Estrutura de asmdefs, namespace e testes
**Já concluído na `develop` (PR #132):**
- `Assets/Game/HelpIR.asmdef` criado (com `Unity.InputSystem`, `Unity.TextMeshPro`, `UnityEngine.UI`).
- `Assets/Game/Tests/EditMode/HelpIR.Tests.EditMode.asmdef` e `Assets/Game/Tests/PlayMode/HelpIR.Tests.PlayMode.asmdef` criados (com `Unity.InputSystem.TestFramework`).
- `"testables": ["com.unity.inputsystem"]` adicionado ao `Packages/manifest.json`.
- Teste EditMode mínimo criado em `Assets/Game/Tests/EditMode/HelpIRSetupTests.cs`.
- Todos os scripts em `Assets/Game/Scripts/`, `Assets/Game/ScriptableObjects/` e `Assets/Game/Settings/` estão no `namespace HelpIR`.
- Scripts renomeados (`MenuPrincipalController.cs` e `FaseDataSO.cs`) com GUIDs preservados em `Menu.unity` e nos 4 `Fase_*.asset`.

**Pendências:**
- [ ] **Assembly faltante — `Agentes.Runtime`:** `Assets/Game/HelpIR.asmdef` ainda não referencia `Agentes.Runtime` porque esse pacote/assembly ainda não existe no repositório. Assim que for adicionado ao projeto, incluí-lo em `references` de `HelpIR.asmdef`.

---

### 2. T-01.1.2 — PR `fase0` → `develop`, Canvas Scaler e build de Windows
**Já concluído na `develop` (PRs #130 e #133):**
- PR `fase0` → `develop` integrado (`25572d1`).
- Todos os 3 `CanvasScaler` (`Menu.unity`, `Gameplay.unity` e `Results.unity`) padronizados para `Scale With Screen Size`, referência `1920×1080`, `Match Width Or Height = 0.5`.
- Resolução padrão em `ProjectSettings/ProjectSettings.asset` atualizada para `1920×1080`.
- Testes PlayMode de fluxo de cenas criados em `Assets/Game/Tests/PlayMode/SceneFlowPlayModeTests.cs` (eliminando o aviso de asmdef vazio).
- Correção de `DirectoryNotFoundException` em `TelemetryManager.SalvarArquivoLocal()` (criação automática do diretório `Application.persistentDataPath`).

**Pendências:**
- [ ] **Módulo Unity faltante — Build de Windows:** o ambiente Linux atual (`Unity 6000.5.7f1`) só tem `LinuxStandaloneSupport` e `WebGLSupport` instalados. É necessário instalar o módulo **Windows Build Support (Mono)** via Unity Hub/CLI (ou gerar a build em uma máquina Windows).
- [ ] **Gerar build de Windows fora do repositório:** após habilitar o suporte Windows, gerar o `.exe` em uma pasta fora do repositório (ex.: `../builds/help-ir-windows/`).
- [ ] **Teste em PC sem Unity (critério de aceite da US-01.1):** executar a build de Windows em um PC sem Unity instalado, ir do menu até o fim da Fase 1 e verificar que o `Player.log` não contém nenhuma exception.
- [ ] **Reteste da telemetria offline:** confirmar na build nova que a entrega final da Fase 1 cria a pasta automaticamente e grava o arquivo `helpir_telemetria_fase1_*.json` sem `DirectoryNotFoundException`.
- [ ] **Validação visual em 16:9 (requisito §10.3-2):** conferir visualmente em Play Mode e na build (`1920×1080`, além de `1280×720` e `1366×768`) que HUD, botões e cards não são cortados nas cenas `Menu`, `Gameplay` e `Results`.

---

### 3. T-01.1.3 — Cenas no Build Settings
**Já concluído na `develop`:**
- `ProjectSettings/EditorBuildSettings.asset` contém `Menu.unity` (0), `Gameplay.unity` (1) e `Results.unity` (2), todas habilitadas e com GUIDs corretos.
- `Assets/Settings/Build Profiles/Linux.asset` espelha a mesma lista e ordem.

**Pendências:**
- Nenhuma.

---

### 4. T-01.2.1 — Botões do Menu no `Awake`, ícones grandes e sem texto
**Já feito localmente (ainda não commitado na `develop`):**
- `Assets/Game/Scripts/MenuPrincipalController.cs`: campos `botaoJogar`, `botaoTutorial`, `botaoConfiguracoes` e `botaoSair` adicionados e ligados via `onClick.AddListener(...)` no `Awake()`.
- `Assets/Game/Scenes/Menu.unity`: os 4 campos ligados aos respectivos botões (`Btn_Start`, `Btn_Tutorial`, `Btn_Config`, `Btn_Exit`) e os `OnClick` persistentes antigos removidos (`m_Calls: []`).
- Validado via PlayMode tests em batchmode (`6/6` passaram, `0` exceções).

**Pendências:**
- [ ] **Artes/ícones faltantes (4 sprites de UI):** não existem arquivos `.png`, `.jpg`, `.svg` ou `.psd` em `Assets/Game/`. É necessário criar/importar (ex.: em `Assets/Game/Sprites/UI/`, com `Texture Type = Sprite (2D and UI)` e `Preserve Aspect` marcado):
  - `icon_jogar.png` (`Btn_Start`)
  - `icon_tutorial.png` (`Btn_Tutorial`)
  - `icon_config.png` (`Btn_Config`)
  - `icon_sair.png` (`Btn_Exit`)
- [ ] **Remover os textos dos 4 botões em `Menu.unity`:** apagar (ou desativar) o filho `Text (TMP)` de `Btn_Start`, `Btn_Tutorial`, `Btn_Config` e `Btn_Exit` após aplicar os ícones grandes (requisito §10.2 Linguístico).
- [ ] **Ajuste de tamanho/layout dos botões:** garantir que os ícones fiquem grandes, nítidos e sem cortes em `1920×1080`, `1280×720` e `1366×768`.
- [ ] **Testes manuais pós-ícones:**
  - Clicar em cada um dos 4 botões e confirmar que cada ação dispara uma única vez.
  - Navegar e acionar os 4 botões pelo teclado (`Tab`/setas + `Enter`/`Espaço`, requisitos §2.2 e §7.4).
  - Reexecutar `SceneFlowPlayModeTests` no Test Runner após salvar a cena.
- [ ] **Commit e PR da `T-01.2.1`:** as alterações em `MenuPrincipalController.cs` e `Menu.unity` ainda estão apenas locais no working tree (fora da `develop`).

---

### 5. T-01.2.2 e T-01.2.3 — Métodos do Menu e Carrossel de Fases
**Já concluído na `develop`:**
- Métodos `ClicarStart`, `FecharSelecaoFases`, `ClicarTutorial`, `ClicarOptions`, `FecharOptions` e `ClicarExit` implementados em `MenuPrincipalController.cs`.
- Carrossel implementado em `LevelSliderController.cs` e `Image_CardFase.prefab` (cor de destaque, número/treino, rótulos `"Fumaça"` / `"Bloqueio"`, seleção da fase no `GameManager`).

**Pendências:**
- [ ] **Typo de UI no seletor de fases (`Menu.unity`):** o botão `Button_Previous` exibe o texto `"Anteior"` (em vez de `"Anterior"`). Corrigir no Inspector da cena `Menu.unity` (linha 2737).
- [ ] **Testes automatizados ausentes para o carrossel:** não há teste PlayMode verificando clique nos botões do Menu (`Btn_Start` abrindo `Panel_SelecaoFases`, `Btn_Config` abrindo `Panel_Options`, etc.) nem seleção de fase no `LevelSliderController` atualizando `GameManager.Instance.faseAtualSelecionada`.
- [ ] **Revisão da referência em `Menu.unity`:** o botão `FecharSelecaoFases` ainda mantém `m_TargetAssemblyTypeName: MenuPrincipalController, Assembly-CSharp` (resquício antes da criação do asmdef `HelpIR`). O Unity resolve pelo `fileID`/GUID em runtime, mas vale abrir e salvar/re-selecionar no Inspector para manter o YAML limpo.

---

### 6. Pendências Gerais de Projeto / Repositório
- [ ] **`Documentation/task.md` e `Documentation/pendencias.md` não rastreados:** decidir se serão versionados no git ou mantidos apenas localmente (ou adicionados ao `.gitignore`).
- [ ] **Documentação/alinhamento do `ABD`:** `T-01.2.2` em `task.md` ainda cita `(em MainMenuController.cs)` mesmo após a renomeação para `MenuPrincipalController.cs`.
- [ ] **Padronização de `Text (TMP)` e assets automáticos:** `Assets/Settings/Build Profiles/Linux.asset` está commitado na `develop`; ao gerar a build de Windows, evitar commitar perfis locais desnecessários caso não façam parte do padrão da equipe.
