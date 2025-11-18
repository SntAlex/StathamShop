using System.Text.Json.Serialization;

namespace MarketplaceData.Inner.ModelsWildberries;

public record SupplyJson
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("done")]
    public bool IsDone { get; set; }
}