using System;
using Data.Abstractions;
using System.ComponentModel.DataAnnotations;
namespace Data.Entities;

public class Review : BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }
    
    [StringLength(1000)]
    public string Comment { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public int ReviewerId { get; set; } // User giving the review
    
    [Required]
    public int RevieweeId { get; set; } // User receiving the review
    
    public int? OrderId { get; set; } // Optional: link to specific order
    
    // Navigation Properties
    public virtual User Reviewer { get; set; }
    public virtual User Reviewee { get; set; }
    public virtual Order Order { get; set; }
}
