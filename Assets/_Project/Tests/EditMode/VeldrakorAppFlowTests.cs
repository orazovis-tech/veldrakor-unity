using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using Veldrakor.Runtime;
using Veldrakor.Runtime.Localization;

namespace Veldrakor.Tests.EditMode
{
    public sealed class VeldrakorAppFlowTests
    {
        [Test]
        public void StateSwitchesAppFlowMode()
        {
            var gameObject = new GameObject("App Flow State");
            var state = gameObject.AddComponent<VeldrakorAppFlowState>();

            state.SetMode(AppFlowMode.Combat);

            Assert.That(state.CurrentMode, Is.EqualTo(AppFlowMode.Combat));

            Object.DestroyImmediate(gameObject);
        }

        [Test]
        public void ControllerRendersSelectedMode()
        {
            var root = new GameObject("App Flow");
            var state = root.AddComponent<VeldrakorAppFlowState>();
            var controller = root.AddComponent<VeldrakorAppFlowPresenter>();
            var title = new GameObject("Title").AddComponent<Text>();
            var body = new GameObject("Body").AddComponent<Text>();
            var button = new GameObject("Combat Button").AddComponent<Button>();

            controller.Configure(state, title, body, new[] { button });
            controller.SetMode(AppFlowMode.Combat);

            Assert.That(title.text, Does.Contain("Бой"));
            Assert.That(body.text, Does.Contain("Пепельный волк"));

            controller.Render(AppFlowMode.Combat, VeldrakorLanguage.En);

            Assert.That(title.text, Does.Contain("Combat"));
            Assert.That(body.text, Does.Contain("Ashen Wolf"));

            Object.DestroyImmediate(button.gameObject);
            Object.DestroyImmediate(body.gameObject);
            Object.DestroyImmediate(title.gameObject);
            Object.DestroyImmediate(root);
        }
    }
}

