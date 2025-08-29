using System;
using Data.Abstractions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Enums;
using Data.Entities;

public class Product:BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; }
    
    [Required]
    [StringLength(2000)]
    public string Description { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    
    [Required]
    public int Quantity { get; set; }
    
    [Required]
    public ProductCondition Condition { get; set; }
    
    [Required]
    public ProductType Type { get; set; } // Product or Service
    
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public int UserId { get; set; } // Seller
    
    [Required]
    public int CategoryId { get; set; }
    public int SellerId { get; set; }
    public User Seller { get; set; }
    // Navigation Properties
    public virtual User User { get; set; }
    public virtual Category Category { get; set; }
    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public virtual ICollection<ProductVariation> ProductVariations { get; set; } = new List<ProductVariation>();
}