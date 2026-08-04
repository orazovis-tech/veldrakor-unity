namespace Veldrakor.Runtime.GameData
{
    public readonly struct VeldrakorClassDefinition
    {
        public VeldrakorClassDefinition(string id, string displayName, string role, string summary)
        {
            Id = id;
            DisplayName = displayName;
            Role = role;
            Summary = summary;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string Role { get; }
        public string Summary { get; }
    }
}

