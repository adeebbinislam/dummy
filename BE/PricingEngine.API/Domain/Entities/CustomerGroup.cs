using System.ComponentModel.DataAnnotations;

namespace PricingEngine.API.Domain.Entities;

public class CustomerGroup
{
    [Key]
    public Guid CustomerGroupId { get; set; }

    [Required]
    [MaxLength(100)]
    public string GroupName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;
}
