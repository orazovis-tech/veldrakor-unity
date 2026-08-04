using NUnit.Framework;
using Veldrakor.Runtime.GameData;

namespace Veldrakor.Tests.EditMode
{
    public sealed class VeldrakorGameDataTests
    {
        [Test]
        public void StarterClassesAreAvailable()
        {
            Assert.That(VeldrakorGameData.Classes.Count, Is.EqualTo(3));
            Assert.That(VeldrakorGameData.GetClass("warrior").DisplayName, Is.EqualTo("Warrior"));
        }

        [Test]
        public void StarterZoneAndEncounterAreAvailable()
        {
            Assert.That(VeldrakorGameData.StarterZone.Id, Is.EqualTo("ashen-woods"));
            Assert.That(VeldrakorGameData.StarterEncounter.EnemyName, Is.EqualTo("Ashen Wolf"));
        }
    }
}
