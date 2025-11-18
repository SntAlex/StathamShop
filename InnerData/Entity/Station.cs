using System.ComponentModel.DataAnnotations;

namespace InnerData.Entity;

public class Station
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = "";

    // Which shops are attached
    public bool UseOzon { get; set; }
    public bool UseWildberries { get; set; }

    // many-to-many with Category through StationCategory
    public List<StationCategory> StationCategories { get; set; } = new();
    public MachineStationMapping? MachineStationMapping { get; set; } 
}