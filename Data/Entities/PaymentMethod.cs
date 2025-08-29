using System;
using System.ComponentModel.DataAnnotations;
using Data.Abstractions;
using Data.Enums;
namespace Data.Entities;

public class PaymentMethod : BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public PaymentMethodType Type { get; set; }
    
    [Required]
    [StringLength(100)]
    public string DisplayName { get; set; } // e.g., "**** **** **** 1234"
    
    [StringLength(50)]
    public string LastFourDigits { get; set; }
    
    [StringLength(50)]
    public string ExpiryMonth { get; set; }
    
    [StringLength(50)]
    public string ExpiryYear { get; set; }
    
    [StringLength(100)]
    public string CardHolderName { get; set; }
    
    public bool IsDefault { get; set; } = false;
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Key
    [Required]
    public int UserId { get; set; }
    
    // Navigation Property
    public virtual User User { get; set; }
}
