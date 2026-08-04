using NUnit.Framework;
using System.IO;

namespace Veldrakor.Tests.EditMode
{
    public sealed class VeldrakorProjectSettingsTests
    {
        [Test]
        public void PlayerSettingsSupportStandaloneUiInputModule()
        {
            var projectSettings = File.ReadAllText("ProjectSettings/ProjectSettings.asset");

            Assert.That(projectSettings, Does.Contain("activeInputHandler: 2"));
        }
    }
}
