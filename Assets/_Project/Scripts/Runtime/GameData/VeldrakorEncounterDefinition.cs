namespace Veldrakor.Runtime.GameData
{
    public readonly struct VeldrakorEncounterDefinition
    {
        public VeldrakorEncounterDefinition(string id, string displayName, string enemyName, int enemyLevel, string summary)
        {
            Id = id;
            DisplayName = displayName;
            EnemyName = enemyName;
            EnemyLevel = enemyLevel;
            Summary = summary;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string EnemyName { get; }
        public int EnemyLevel { get; }
        public string Summary { get; }
    }
}

