namespace WbOzonAdminUI.Entity;

public class StationCategory
{
    public int StationId { get; set; }
    public Station Station { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}