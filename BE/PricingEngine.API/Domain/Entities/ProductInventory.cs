using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PricingEngine.API.Domain.Entities;

public class ProductInventory
{
    [Key]
    public Guid ProductInventoryId { get; set; }

    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public int QuantityOnHand { get; set; } = 0;

    public int? ReorderLevel { get; set; }

    [Required]
    public DateTime LastUpdated { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;
}
