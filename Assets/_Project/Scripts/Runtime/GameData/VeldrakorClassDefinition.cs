namespace Veldrakor.Runtime.GameData
{
    public readonly struct VeldrakorClassDefinition
    {
        public VeldrakorClassDefinition(string id, string nameKey, string roleKey, string summaryKey)
        {
            Id = id;
            NameKey = nameKey;
            RoleKey = roleKey;
            SummaryKey = summaryKey;
        }

        public string Id { get; }
        public string NameKey { get; }
        public string RoleKey { get; }
        public string SummaryKey { get; }
    }
}
