using System.Collections.Generic;
using System.Linq;

namespace Veldrakor.Runtime.GameData
{
    public static class VeldrakorGameData
    {
        private static readonly VeldrakorClassDefinition[] ClassDefinitions =
        {
            new("warrior", "class.warrior.name", "class.warrior.role", "class.warrior.summary"),
            new("mage", "class.mage.name", "class.mage.role", "class.mage.summary"),
            new("rogue", "class.rogue.name", "class.rogue.role", "class.rogue.summary")
        };

        private static readonly VeldrakorZoneDefinition StarterZoneDefinition =
            new("ashen-woods", "zone.ashen-woods.name", 1, "zone.ashen-woods.summary");

        private static readonly VeldrakorEncounterDefinition StarterEncounterDefinition =
            new("ashen-wolf", "encounter.ashen-wolf.name", "encounter.ashen-wolf.enemy", 1, "encounter.ashen-wolf.summary");

        public static IReadOnlyList<VeldrakorClassDefinition> Classes => ClassDefinitions;
        public static VeldrakorZoneDefinition StarterZone => StarterZoneDefinition;
        public static VeldrakorEncounterDefinition StarterEncounter => StarterEncounterDefinition;

        public static VeldrakorClassDefinition GetClass(string id)
        {
            return ClassDefinitions.First(definition => definition.Id == id);
        }
    }
}
