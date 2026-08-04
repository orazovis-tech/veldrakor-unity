namespace Veldrakor.Runtime.GameData
{
    public readonly struct VeldrakorEncounterDefinition
    {
        public VeldrakorEncounterDefinition(string id, string nameKey, string enemyNameKey, int enemyLevel, string summaryKey)
        {
            Id = id;
            NameKey = nameKey;
            EnemyNameKey = enemyNameKey;
            EnemyLevel = enemyLevel;
            SummaryKey = summaryKey;
        }

        public string Id { get; }
        public string NameKey { get; }
        public string EnemyNameKey { get; }
        public int EnemyLevel { get; }
        public string SummaryKey { get; }
    }
}
