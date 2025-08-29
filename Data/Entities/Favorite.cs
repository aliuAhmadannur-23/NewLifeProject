using System;
using System.ComponentModel.DataAnnotations;
using Data.Abstractions;

namespace Data.Entities;

public class Favorite : BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public int UserId { get; set; }
    
    [Required]
    public int ProductId { get; set; }
    
    // Navigation Properties
    public virtual User User { get; set; }
    public virtual Product Product { get; set; }
}