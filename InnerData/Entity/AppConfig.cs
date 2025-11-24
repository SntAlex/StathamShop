using System.ComponentModel.DataAnnotations;

namespace InnerData.Entity;

public class AppConfig
{
    [Key]
    public int Id { get; set; } = 1; // singleton config row

    // Password
    public string? PasswordHash { get; set; } // base64
    public string? PasswordSalt { get; set; } // base64

    // Tokens
    public string? WildberriesToken { get; set; }
    public string? OzonToken { get; set; }

    public int MinMetricSupplies { get; set; } = 1;
}