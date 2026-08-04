using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using Veldrakor.Runtime;
using Veldrakor.Runtime.Localization;

namespace Veldrakor.Tests.EditMode
{
    public sealed class VeldrakorAppShellTests
    {
        [Test]
        public void StateSwitchesShellMode()
        {
            var gameObject = new GameObject("Shell State");
            var state = gameObject.AddComponent<VeldrakorAppShellState>();

            state.SetMode(AppShellMode.Combat);

            Assert.That(state.CurrentMode, Is.EqualTo(AppShellMode.Combat));

            Object.DestroyImmediate(gameObject);
        }

        [Test]
        public void ControllerRendersSelectedMode()
        {
            var root = new GameObject("App Shell");
            var state = root.AddComponent<VeldrakorAppShellState>();
            var controller = root.AddComponent<VeldrakorAppShellController>();
            var title = new GameObject("Title").AddComponent<Text>();
            var body = new GameObject("Body").AddComponent<Text>();
            var button = new GameObject("Combat Button").AddComponent<Button>();

            controller.Configure(state, title, body, new[] { button });
            controller.SetMode(AppShellMode.Combat);

            Assert.That(title.text, Does.Contain("Бой"));
            Assert.That(body.text, Does.Contain("Пепельный волк"));

            controller.Render(AppShellMode.Combat, VeldrakorLanguage.En);

            Assert.That(title.text, Does.Contain("Combat"));
            Assert.That(body.text, Does.Contain("Ashen Wolf"));

            Object.DestroyImmediate(button.gameObject);
            Object.DestroyImmediate(body.gameObject);
            Object.DestroyImmediate(title.gameObject);
            Object.DestroyImmediate(root);
        }
    }
}

