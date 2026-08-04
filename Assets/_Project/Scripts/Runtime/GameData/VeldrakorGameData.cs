using System.Collections.Generic;
using System.Linq;

namespace Veldrakor.Runtime.GameData
{
    public static class VeldrakorGameData
    {
        private static readonly VeldrakorClassDefinition[] ClassDefinitions =
        {
            new("warrior", "Warrior", "Frontline", "Durable melee fighter built around pressure and survival."),
            new("mage", "Mage", "Caster", "Fragile damage dealer built around burst windows and control."),
            new("rogue", "Rogue", "Skirmisher", "Fast attacker built around tempo, interrupts and opportunistic damage.")
        };

        private static readonly VeldrakorZoneDefinition StarterZoneDefinition =
            new("ashen-woods", "Ashen Woods", 1, "A burned border forest where the first route teaches movement from preparation to combat.");

        private static readonly VeldrakorEncounterDefinition StarterEncounterDefinition =
            new("ashen-wolf", "First Hunt", "Ashen Wolf", 1, "A single enemy encounter used to validate the first combat screen before real formulas arrive.");

        public static IReadOnlyList<VeldrakorClassDefinition> Classes => ClassDefinitions;
        public static VeldrakorZoneDefinition StarterZone => StarterZoneDefinition;
        public static VeldrakorEncounterDefinition StarterEncounter => StarterEncounterDefinition;

        public static VeldrakorClassDefinition GetClass(string id)
        {
            return ClassDefinitions.First(definition => definition.Id == id);
        }
    }
}

