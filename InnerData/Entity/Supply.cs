namespace InnerData.Entity;

public class Supply
{
    public string SupplyId { get; set; } = string.Empty;
    public List<Order> Orders { get; set; } = [];
}