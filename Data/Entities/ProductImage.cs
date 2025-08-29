using System;
using Data.Abstractions;
namespace Data.Entities;
using System.ComponentModel.DataAnnotations;
public class ProductImage:BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string ImageUrl { get; set; }=default!;

    [StringLength(200)]
    public string AltText { get; set; }=default!;
    public int Order { get; set; } = 0; // For ordering images
    
    public bool IsPrimary { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Key
    [Required]
    public int ProductId { get; set; }
    
    // Navigation Property
    public virtual Product Product { get; set; }=default!;
}