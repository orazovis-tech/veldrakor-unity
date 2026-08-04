using System.Collections.Generic;

namespace Veldrakor.Runtime.Localization
{
    public static class VeldrakorLocalization
    {
        public const VeldrakorLanguage DefaultLanguage = VeldrakorLanguage.Ru;

        private static readonly Dictionary<VeldrakorLanguage, Dictionary<string, string>> TextByLanguage = new()
        {
            {
                VeldrakorLanguage.Ru,
                new Dictionary<string, string>
                {
                    { "app.title.character", "Велдракор - Персонаж" },
                    { "app.title.zone", "Велдракор - Зона" },
                    { "app.title.combat", "Велдракор - Бой" },
                    { "app.character.prefix", "Стартовые классы" },
                    { "app.zone.level", "уровень" },
                    { "navigation.character", "Персонаж" },
                    { "navigation.zone", "Зона" },
                    { "navigation.combat", "Бой" },
                    { "class.warrior.name", "Воин" },
                    { "class.warrior.role", "Передняя линия" },
                    { "class.warrior.summary", "Живучий боец ближнего боя, построенный вокруг давления и выживания." },
                    { "class.mage.name", "Маг" },
                    { "class.mage.role", "Заклинатель" },
                    { "class.mage.summary", "Хрупкий источник урона, построенный вокруг взрывных окон и контроля." },
                    { "class.rogue.name", "Разбойник" },
                    { "class.rogue.role", "Налетчик" },
                    { "class.rogue.summary", "Быстрый атакующий класс, построенный вокруг темпа, прерываний и удобного момента." },
                    { "zone.ashen-woods.name", "Пепельный лес" },
                    { "zone.ashen-woods.summary", "Выжженное пограничье, где первый маршрут учит переходу от подготовки к бою." },
                    { "encounter.ashen-wolf.name", "Первая охота" },
                    { "encounter.ashen-wolf.enemy", "Пепельный волк" },
                    { "encounter.ashen-wolf.summary", "Один противник для проверки первого боевого экрана до появления настоящих формул." }
                }
            },
            {
                VeldrakorLanguage.En,
                new Dictionary<string, string>
                {
                    { "app.title.character", "Veldrakor - Character" },
                    { "app.title.zone", "Veldrakor - Zone" },
                    { "app.title.combat", "Veldrakor - Combat" },
                    { "app.character.prefix", "Starter classes" },
                    { "app.zone.level", "level" },
                    { "navigation.character", "Character" },
                    { "navigation.zone", "Zone" },
                    { "navigation.combat", "Combat" },
                    { "class.warrior.name", "Warrior" },
                    { "class.warrior.role", "Frontline" },
                    { "class.warrior.summary", "Durable melee fighter built around pressure and survival." },
                    { "class.mage.name", "Mage" },
                    { "class.mage.role", "Caster" },
                    { "class.mage.summary", "Fragile damage dealer built around burst windows and control." },
                    { "class.rogue.name", "Rogue" },
                    { "class.rogue.role", "Skirmisher" },
                    { "class.rogue.summary", "Fast attacker built around tempo, interrupts and opportunistic damage." },
                    { "zone.ashen-woods.name", "Ashen Woods" },
                    { "zone.ashen-woods.summary", "A burned border forest where the first route teaches movement from preparation to combat." },
                    { "encounter.ashen-wolf.name", "First Hunt" },
                    { "encounter.ashen-wolf.enemy", "Ashen Wolf" },
                    { "encounter.ashen-wolf.summary", "A single enemy encounter used to validate the first combat screen before real formulas arrive." }
                }
            }
        };

        public static IReadOnlyCollection<VeldrakorLanguage> SupportedLanguages => TextByLanguage.Keys;

        public static string Text(string key, VeldrakorLanguage language = DefaultLanguage)
        {
            if (TextByLanguage.TryGetValue(language, out var languageText) && languageText.TryGetValue(key, out var value))
            {
                return value;
            }

            return TextByLanguage[DefaultLanguage].TryGetValue(key, out var fallbackValue)
                ? fallbackValue
                : key;
        }
    }
}
