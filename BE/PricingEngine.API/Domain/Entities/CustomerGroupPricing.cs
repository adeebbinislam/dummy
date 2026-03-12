using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PricingEngine.API.Domain.Entities;

public class CustomerGroupPricing
{
    [Key]
    public Guid CustomerGroupPricingId { get; set; }

    [Required]
    public Guid CustomerGroupId { get; set; }

    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public int MinQuantity { get; set; }

    public int? MaxQuantity { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;

    [ForeignKey(nameof(CustomerGroupId))]
    public CustomerGroup CustomerGroup { get; set; } = null!;

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;
}
