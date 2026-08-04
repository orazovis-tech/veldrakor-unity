namespace Veldrakor.Runtime.GameData
{
    public readonly struct VeldrakorZoneDefinition
    {
        public VeldrakorZoneDefinition(string id, string displayName, int recommendedLevel, string summary)
        {
            Id = id;
            DisplayName = displayName;
            RecommendedLevel = recommendedLevel;
            Summary = summary;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public int RecommendedLevel { get; }
        public string Summary { get; }
    }
}

