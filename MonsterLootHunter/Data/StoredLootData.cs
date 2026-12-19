using Newtonsoft.Json;

namespace MonsterLootHunter.Data;

[Serializable]
public class StoredLootData
{
    public const string CurrentVersion = "1.7.24.7";
    public string StoredDataVersion = CurrentVersion;
    public Dictionary<string, LootData> StoredData = new();
    public Dictionary<uint, string> NormalizedNames = new();

    [JsonIgnore]
    public bool HasAnyData => StoredData.Count != 0;
}
