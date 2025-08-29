using System;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Presentation.Models;

public class OrderViewModel
{
    public int Id { get; set; }
    public string Buyer { get; set; } = default!;
    public int TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}
