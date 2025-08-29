using System;

namespace Presentation.Models;

public class ProductViewModel
{
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public string Seller { get; set; } = default!;
}
