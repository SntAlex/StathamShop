using System.ComponentModel.DataAnnotations;

namespace WbOzonAdminUI.Entity;

public class Category
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = "";

    // Filters stored as JSON in DB via value converter
    public List<string> Filters { get; set; } = new();
}