using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace HelpIR.Tests.PlayMode
{
    public class SceneFlowPlayModeTests
    {
        private static readonly Vector2 ExpectedReferenceResolution = new Vector2(1920f, 1080f);
        private const float ExpectedMatchWidthOrHeight = 0.5f;

        private readonly List<string> _exceptions = new List<string>();

        [SetUp]
        public void SetUp()
        {
            _exceptions.Clear();
            Time.timeScale = 1f;
            Application.logMessageReceived += HandleLogMessage;
        }

        [TearDown]
        public void TearDown()
        {
            Application.logMessageReceived -= HandleLogMessage;
            Time.timeScale = 1f;
        }

        private void HandleLogMessage(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Exception)
                _exceptions.Add($"{condition}\n{stackTrace}");
        }

        private static IEnumerator LoadSceneAndWait(string sceneName)
        {
            AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneName);
            Assert.IsNotNull(loadOp, $"SceneManager.LoadSceneAsync retornou null para a cena '{sceneName}'.");

            while (!loadOp.isDone)
                yield return null;

            // Aguarda um frame extra para Start() e inicializações de UI rodarem.
            yield return null;

            Assert.AreEqual(sceneName, SceneManager.GetActiveScene().name,
                $"A cena ativa esperada era '{sceneName}'.");
        }

        private static void AssertCanvasScalerForPC(string sceneName)
        {
            CanvasScaler[] scalers = Object.FindObjectsByType<CanvasScaler>(FindObjectsSortMode.None);
            Assert.IsNotEmpty(scalers, $"Nenhum CanvasScaler encontrado na cena '{sceneName}'.");

            foreach (CanvasScaler scaler in scalers)
            {
                Assert.AreEqual(CanvasScaler.ScaleMode.ScaleWithScreenSize, scaler.uiScaleMode,
                    $"[{sceneName}] CanvasScaler '{scaler.name}' não está em ScaleWithScreenSize.");
                Assert.AreEqual(ExpectedReferenceResolution, scaler.referenceResolution,
                    $"[{sceneName}] CanvasScaler '{scaler.name}' não está com referência 1920x1080.");
                Assert.AreEqual(CanvasScaler.ScreenMatchMode.MatchWidthOrHeight, scaler.screenMatchMode,
                    $"[{sceneName}] CanvasScaler '{scaler.name}' não está em MatchWidthOrHeight.");
                Assert.AreEqual(ExpectedMatchWidthOrHeight, scaler.matchWidthOrHeight, 0.001f,
                    $"[{sceneName}] CanvasScaler '{scaler.name}' não está com matchWidthOrHeight = 0.5.");
            }
        }

        private void AssertNoExceptions(string context)
        {
            Assert.IsEmpty(_exceptions,
                $"Exceções capturadas durante '{context}':\n{string.Join("\n---\n", _exceptions)}");
        }

        [UnityTest]
        public IEnumerator MenuScene_HasValidCanvasScalerAndController()
        {
            yield return LoadSceneAndWait("Menu");

            MenuPrincipalController menu = Object.FindFirstObjectByType<MenuPrincipalController>();
            Assert.IsNotNull(menu, "MenuPrincipalController não encontrado na cena Menu.");
            Assert.IsNotNull(GameManager.Instance, "GameManager.Instance não foi inicializado na cena Menu.");

            AssertCanvasScalerForPC("Menu");
            AssertNoExceptions(nameof(MenuScene_HasValidCanvasScalerAndController));
        }

        [UnityTest]
        public IEnumerator GameplayScene_HasValidCanvasScalerAndLoadsWithoutExceptions()
        {
            yield return LoadSceneAndWait("Gameplay");

            AssertCanvasScalerForPC("Gameplay");
            AssertNoExceptions(nameof(GameplayScene_HasValidCanvasScalerAndLoadsWithoutExceptions));
        }

        [UnityTest]
        public IEnumerator ResultsScene_HasValidCanvasScalerAndController()
        {
            yield return LoadSceneAndWait("Results");

            ResultsController results = Object.FindFirstObjectByType<ResultsController>();
            Assert.IsNotNull(results, "ResultsController não encontrado na cena Results.");

            AssertCanvasScalerForPC("Results");
            AssertNoExceptions(nameof(ResultsScene_HasValidCanvasScalerAndController));
        }

        [UnityTest]
        public IEnumerator FullSceneFlow_MenuToGameplayToResultsToMenu_NoExceptions()
        {
            yield return LoadSceneAndWait("Menu");
            MenuPrincipalController menu = Object.FindFirstObjectByType<MenuPrincipalController>();
            Assert.IsNotNull(menu, "MenuPrincipalController não encontrado na cena Menu.");

            // Transição Menu -> Gameplay (mesmo caminho do botão Tutorial no Menu)
            menu.ClicarTutorial();
            yield return null;
            yield return null;
            Assert.AreEqual("Gameplay", SceneManager.GetActiveScene().name,
                "ClicarTutorial() não carregou a cena Gameplay.");

            // Transição Gameplay -> Results
            yield return LoadSceneAndWait("Results");
            ResultsController results = Object.FindFirstObjectByType<ResultsController>();
            Assert.IsNotNull(results, "ResultsController não encontrado na cena Results.");

            // Transição Results -> Menu (mesmo caminho do botão Voltar para Menu)
            results.VoltarParaMenu();
            yield return null;
            yield return null;
            Assert.AreEqual("Menu", SceneManager.GetActiveScene().name,
                "VoltarParaMenu() não retornou para a cena Menu.");

            AssertNoExceptions(nameof(FullSceneFlow_MenuToGameplayToResultsToMenu_NoExceptions));
        }
    }
}
