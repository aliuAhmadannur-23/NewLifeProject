using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Data.Abstractions;
namespace Data.Entities;

// Conversation Entity
public class Conversation : BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int User1Id { get; set; }
    
    [Required]
    public int User2Id { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;
    
    // Navigation Properties
    public virtual User User1 { get; set; }
    public virtual User User2 { get; set; }
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}