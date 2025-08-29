using System;
using Data.Abstractions;
using Data.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Data.Entities;

// Address Entity
public class Address : BaseEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Street { get; set; }
    
    [Required]
    [StringLength(100)]
    public string City { get; set; }
    
    [Required]
    [StringLength(100)]
    public string State { get; set; }
    
    [Required]
    [StringLength(20)]
    public string PostalCode { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Country { get; set; }
    
    [Required]
    public AddressType Type { get; set; }
    
    public bool IsDefault { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Key
    [Required]
    public int UserId { get; set; }
    
    // Navigation Property
    public virtual User User { get; set; }
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}