using System.Text.Json.Serialization;

namespace MarketplaceData.Inner.ModelsWildberries;

public record OrderList
{
    [JsonPropertyName("orders")]
    public IEnumerable<OrderJson> Orders { get; set; }  = new List<OrderJson>();
}