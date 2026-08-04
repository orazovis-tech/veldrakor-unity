using NUnit.Framework;
using Veldrakor.Runtime.Localization;

namespace Veldrakor.Tests.EditMode
{
    public sealed class VeldrakorLocalizationTests
    {
        [Test]
        public void RussianIsDefaultLanguage()
        {
            Assert.That(VeldrakorLocalization.DefaultLanguage, Is.EqualTo(VeldrakorLanguage.Ru));
            Assert.That(VeldrakorLocalization.Text("class.warrior.name"), Is.EqualTo("Воин"));
        }

        [Test]
        public void EnglishLocalizationIsAvailable()
        {
            Assert.That(VeldrakorLocalization.Text("class.warrior.name", VeldrakorLanguage.En), Is.EqualTo("Warrior"));
            Assert.That(VeldrakorLocalization.Text("zone.ashen-woods.name", VeldrakorLanguage.En), Is.EqualTo("Ashen Woods"));
        }

        [Test]
        public void MissingTextFallsBackToKey()
        {
            Assert.That(VeldrakorLocalization.Text("missing.key", VeldrakorLanguage.En), Is.EqualTo("missing.key"));
        }
    }
}

