using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InnerData.Entity;

public class SupplyWb
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string SupplyId { get; set; } = string.Empty;
    public List<OrderWb> Orders { get; set; } = [];
}