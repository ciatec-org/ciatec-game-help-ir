# [EPIC] EP-01: O projeto e o menu #5
**Milestone:** Core

O que o Caique já fez na branch `fase0` vai para a `develop`, com a estrutura que os testes pedem, vira uma build de Windows, e o menu leva à fase escolhida.

**Por que importa:** Todo o resto parte de um projeto que abre, roda e se joga fora do Unity.

**Pronto quando:**

- A `develop` abre sem erro, com o asmdef do jogo e os de teste;
- A build de Windows abre num PC sem Unity;
- O menu leva à fase escolhida no carrossel.

## Itens

- [US-01.1] O projeto da `fase0` abre na `develop` e vira um jogo de PC
- [US-01.2] Escolher a fase no menu e começar

---
ABD: `EP-01`. Fonte: `Documentation/ABD-1-Caique.md`.

# [US-01.2] Escolher a fase no menu e começar #10
**Perfil:** Criança · **Horas:** 2 · **Prioridade:** P1 · **Milestone:** Core · **Issue:** #2

**Depende de:** US-01.1

*Como criança, quero ver poucos botões grandes, com ícones, e escolher a fase no carrossel, para que eu comece a jogar sem precisar ler.*

**Requisitos do SGDD que ela realiza:**

- §10.3-1, LA-09 — o menu mostra [Jogar], [Tutorial] e [Configurações], com ícones grandes, e [Sair], que fecha o jogo (conforme a implementação do aluno)
- §10.2 Linguístico — nenhum botão depende de texto para ser entendido
- §10.3-1 — cada botão leva à tela certa
- §2.2, §7.4 — os botões respondem ao clique do mouse e ao teclado
- §10.3-1, LA-13 — [Jogar] abre o seletor de fases, e tocar o card central abre a fase (conforme a implementação do aluno)

**Cenários de aceite:**

- Dado o menu aberto, quando a criança toca em [Jogar], então o seletor de fases abre, e tocar o card central abre a fase.
- Dado o menu aberto, quando ela toca em [Configurações], então o painel abre por cima do menu, e fechar volta ao menu.

| Task | O que fazer | Horas e camada |
| --- | --- | --- |
| T-01.2.1 | Ligar no `Awake` do `MenuPrincipalController` os botões dos campos `botaoJogar`, `botaoTutorial`, `botaoConfiguracoes` e `botaoSair` aos métodos que já existem (`ClicarStart`, `ClicarTutorial`, `ClicarOptions` e `ClicarExit`); na cena Menu, deixar os quatro botões com ícones grandes e sem texto, ligá-los aos campos e apagar o OnClick antigo de cada um, para cada clique chamar o método uma vez só | 2 h · presentation |
| T-01.2.2 | O `MenuPrincipalController` (em `MainMenuController.cs`): [Start] abre o seletor de fases (`ClicarStart` e `FecharSelecaoFases`, :10-20); [Tutorial] carrega a Gameplay com a Fase 0 (`ClicarTutorial`, :22-28; `GameManager.SelecionarTutorial` e `faseTutorialPadrao`, GameManager.cs:8, :30-33); o painel de opções abre e fecha (`ClicarOptions` e `FecharOptions`, :30-40); [Sair] fecha o jogo (`ClicarExit`, :42-48) | já existe · presentation |
| T-01.2.3 | O carrossel de fases (`LevelSliderController.cs` e `Image_CardFase.prefab`): cor de destaque e número no card (:35-76), os cards "Fumaça", "Bloqueio" e "(Treino)" (:56, :64-65), e tocar o card central carrega a cena da fase (:163-197), com a fase escolhida no `GameManager` | já existe · presentation |

## Itens

- [T-01.2.1] Ligar no `Awake` do `MenuPrincipalController` os botões dos campos `botaoJogar`, `botaoTutorial`, `botaoConfiguracoes` e `botaoSair` aos métodos que já existem (`ClicarStart`, `ClicarTutorial`, `ClicarOptions` e `ClicarExit`); na cena Menu, deixar os quatro botões com ícones grandes e sem texto, ligá-los aos campos e apagar o OnClick antigo de cada um, para cada clique chamar o método uma vez só
- [T-01.2.2] (já existe) O `MenuPrincipalController` (em `MainMenuController.cs`): [Start] abre o seletor de fases (`ClicarStart` e `FecharSelecaoFases`, :10-20); [Tutorial] carrega a Gameplay com a Fase 0 (`ClicarTutorial`, :22-28; `GameManager.SelecionarTutorial` e `faseTutorialPadrao`, GameManager.cs:8, :30-33); o painel de opções abre e fecha (`ClicarOptions` e `FecharOptions`, :30-40); [Sair] fecha o jogo (`ClicarExit`, :42-48)
- [T-01.2.3] (já existe) O carrossel de fases (`LevelSliderController.cs` e `Image_CardFase.prefab`): cor de destaque e número no card (:35-76), os cards "Fumaça", "Bloqueio" e "(Treino)" (:56, :64-65), e tocar o card central carrega a cena da fase (:163-197), com a fase escolhida no `GameManager`

---
ABD: `US-01.2`. Fonte: `Documentation/ABD-1-Caique.md`.


# [T-01.2.1] Ligar no Awake do MenuPrincipalController os botões dos campos botaoJogar, botaoTutorial, botaoConfiguracoes e botaoSair aos métodos que já existem (ClicarStart, ClicarTutorial, ClicarOptions e ClicarExit); na cena Menu, deixar os quatro botões com ícones grandes e sem texto, ligá-los aos campos e apagar o OnClick antigo de cada um, para cada clique chamar o método uma vez só  #11
## Task

Ligar no `Awake` do `MenuPrincipalController` os botões dos campos `botaoJogar`, `botaoTutorial`, `botaoConfiguracoes` e `botaoSair` aos métodos que já existem (`ClicarStart`, `ClicarTutorial`, `ClicarOptions` e `ClicarExit`); na cena Menu, deixar os quatro botões com ícones grandes e sem texto, ligá-los aos campos e apagar o OnClick antigo de cada um, para cada clique chamar o método uma vez só

- **Horas e camada:** 2 h · presentation

---
ABD: `T-01.2.1`. Fonte: `Documentation/ABD-1-Caique.md`.
