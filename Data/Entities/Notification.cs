using System;
using System.ComponentModel.DataAnnotations;
using Data.Abstractions;
using Data.Enums;
namespace Data.Entities;

public class Notification : BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; }
    
    [Required]
    [StringLength(1000)]
    public string Content { get; set; }
    
    [Required]
    public NotificationType Type { get; set; }
    
    public bool IsRead { get; set; } = false;
    
    public string ActionUrl { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Key
    [Required]
    public int UserId { get; set; }
    
    // Navigation Property
    public virtual User User { get; set; }
}
