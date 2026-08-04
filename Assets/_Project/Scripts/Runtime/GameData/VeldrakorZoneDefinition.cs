namespace Veldrakor.Runtime.GameData
{
    public readonly struct VeldrakorZoneDefinition
    {
        public VeldrakorZoneDefinition(string id, string nameKey, int recommendedLevel, string summaryKey)
        {
            Id = id;
            NameKey = nameKey;
            RecommendedLevel = recommendedLevel;
            SummaryKey = summaryKey;
        }

        public string Id { get; }
        public string NameKey { get; }
        public int RecommendedLevel { get; }
        public string SummaryKey { get; }
    }
}
