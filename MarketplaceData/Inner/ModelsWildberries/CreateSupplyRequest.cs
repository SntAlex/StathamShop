using System.Text.Json.Serialization;

namespace MarketplaceData.Inner.ModelsWildberries;

public record CreateSupplyRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}