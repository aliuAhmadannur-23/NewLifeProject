using System;
using System.ComponentModel.DataAnnotations;
using Data.Abstractions;
namespace Data.Entities;


public class Message : BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(2000)]
    public string Content { get; set; }
    
    public bool IsRead { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public int SenderId { get; set; }
    
    [Required]
    public int ReceiverId { get; set; }
    
    public int? ConversationId { get; set; }
    
    // Navigation Properties
    public virtual User Sender { get; set; }
    public virtual User Receiver { get; set; }
    public virtual Conversation Conversation { get; set; }
}
