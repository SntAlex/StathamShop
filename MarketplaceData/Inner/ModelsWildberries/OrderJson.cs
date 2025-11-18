using System.Text.Json.Serialization;

namespace MarketplaceData.Inner.ModelsWildberries;

public record OrderJson
{
    [JsonPropertyName("id")]
    public long Id { get; set; }
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
    [JsonPropertyName("article")]
    public string Article { get; set; } = string.Empty;
}