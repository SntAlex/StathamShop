using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InnerData.Entity;

public class OrderWb
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long WbId { get; set; }
    public string Article { get; set; } = string.Empty;
    public List<SupplyWb> Supplies { get; set; } = [];
}