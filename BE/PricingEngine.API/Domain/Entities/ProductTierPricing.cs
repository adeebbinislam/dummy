using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PricingEngine.API.Domain.Entities;

public class ProductTierPricing
{
    [Key]
    public Guid ProductTierPricingId { get; set; }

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

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;
}
