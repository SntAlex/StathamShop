namespace InnerData.Entity;

public class Order
{
    public long? WbId { get; set; }
    public long? OzonId { get; set; }
    public string Article { get; set; } = string.Empty;
    public List<Supply> Supplies { get; set; } = [];
}