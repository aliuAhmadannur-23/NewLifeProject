using System;
using Data.Abstractions;
// namespace Data.Entities;


// public class User:BaseEntity
// {
//     public int UserId { get; set; }
//     public string FullName { get; set; } = "";
//     public string Email { get; set; } = "";
//     public string PasswordHash { get; set; } = "";
//     public string Role { get; set; } = "Buyer"; // Buyer, Seller, Admin
//     public string? PhoneNumber { get; set; }
//     public string? ProfilePicture { get; set; }
//     public DateTime DateJoined { get; set; } = DateTime.UtcNow;

//     // Navigation
//     public ICollection<Product> Products { get; set; } = new List<Product>();
//     public ICollection<Order> Orders { get; set; } = new List<Order>();
//     public ICollection<Comment> Comments { get; set; } = new List<Comment>();
// }
using System;
using Data.Enums;
using Data.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// Base User Entity
public class User: BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string UserName { get; set; }
    
    // [Required]
    // [StringLength(100)]
    // public string LastName { get; set; }
    
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; }
    
    [Required]
    public string PasswordHash { get; set; }
    
    [StringLength(15)]
    public string PhoneNumber { get; set; }
    
    [Required]
    public UserRole Role { get; set; } // Buyer, Seller, or Both
    
    public string ProfileImageUrl { get; set; }
    
    public bool IsActive { get; set; } = true;
    public bool IsVerified { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation Properties
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<Review> ReviewsGiven { get; set; } = new List<Review>();
    public virtual ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();
    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
    public virtual ICollection<PaymentMethod> PaymentMethods { get; set; } = new List<PaymentMethod>();
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public virtual ICollection<Message> SentMessages { get; set; } = new List<Message>();
    public virtual ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
