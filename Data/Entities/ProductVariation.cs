// Product Variation Entity (for size, color, etc.)
using Data.Abstractions;
using Data.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class ProductVariation : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } // Size, Color, etc.

    [Required]
    [StringLength(100)]
    public string Value { get; set; } // Small, Red, etc.

    [Column(TypeName = "decimal(18,2)")]
    public decimal? PriceAdjustment { get; set; } = 0;

    public int? QuantityAdjustment { get; set; } = 0;

    // Foreign Key
    [Required]
    public int ProductId { get; set; }

    // Navigation Property
    public virtual Product Product { get; set; }
}
