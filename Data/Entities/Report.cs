using System;
using System.ComponentModel.DataAnnotations;
using Data.Abstractions;
using Data.Enums;
namespace Data.Entities;

public class Report : BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public ReportType Type { get; set; }
    
    [Required]
    [StringLength(1000)]
    public string Reason { get; set; }
    
    [Required]
    public ReportStatus Status { get; set; } 
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public int ReporterId { get; set; }
    
    public int? ProductId { get; set; }
    public int? CommentId { get; set; }
    public int? UserId { get; set; } // Reported user
    
    // Navigation Properties
    public virtual User Reporter { get; set; }
    public virtual Product Product { get; set; }
    public virtual Comment Comment { get; set; }
    public virtual User ReportedUser { get; set; }
}