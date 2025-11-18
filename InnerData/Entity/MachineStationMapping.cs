namespace InnerData.Entity;

public class MachineStationMapping
{
    public int Id { get; set; }
    public string MacAddress { get; set; } = null!;
    public int StationId { get; set; }
    public Station Station { get; set; } = null!;
}