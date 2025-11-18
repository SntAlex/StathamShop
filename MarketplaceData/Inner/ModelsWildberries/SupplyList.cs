using System.Text.Json.Serialization;

namespace MarketplaceData.Inner.ModelsWildberries;

public record SupplyList
{
    [JsonPropertyName("supplies")]
    public IEnumerable<SupplyJson> Supplies { get; set; } = new List<SupplyJson>();
    [JsonPropertyName("next")]
    public long Next { get; set; }
}