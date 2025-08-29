using System;
using Data.Abstractions;
namespace Data.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Comment : BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(1000)]
    public string Content { get; set; }=default!;
    
    [Range(1, 5)]
    public int? Rating { get; set; } // Optional rating with comment
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public int ProductId { get; set; }
    
    [Required]
    public int UserId { get; set; } // Buyer who commented
    
    public int? ParentCommentId { get; set; } // For replies
    
    // Navigation Properties
    public virtual Product Product { get; set; }
    public virtual User User { get; set; }
    public virtual Comment ParentComment { get; set; }
    public virtual ICollection<Comment> Replies { get; set; } = new List<Comment>();
}
