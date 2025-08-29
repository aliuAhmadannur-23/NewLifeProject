using System;
using Data.Abstractions;
namespace Data.Entities;
using Data.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Order:BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(20)]
    public string OrderNumber { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }
    
    [Required]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public int BuyerId { get; set; }
    
    public int? ShippingAddressId { get; set; }
    
    // Navigation Properties
    public virtual User Buyer { get; set; }
    public virtual Address ShippingAddress { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual Payment Payment { get; set; }
}