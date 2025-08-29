using Microsoft.AspNetCore.Mvc;

using Data.Enums; // Change 'Data.Models' to the actual namespace if different
using Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Controllers
{
    public class UserController : Controller
    {
        private readonly NewLifeDbContext _context;

        public UserController(NewLifeDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Dashboard()
        {
            var totalBuyers = await _context.Users.CountAsync(u => u.Role == UserRole.Buyer);
            var totalSellers = await _context.Users.CountAsync(u => u.Role == UserRole.Seller);
            var totalProducts = await _context.Products.CountAsync();
            var totalOrders = await _context.Orders.CountAsync();

            ViewBag.TotalBuyers = totalBuyers;
            ViewBag.TotalSellers = totalSellers;
            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalOrders = totalOrders;

            return View();
        }
            
        public async Task<IActionResult> Buyers()
        {
            var buyers = await _context.Users.Where(u => u.Role == UserRole.Buyer).ToListAsync();
            return View(buyers);
        }

        // View Sellers
        public async Task<IActionResult> Sellers()
        {
            var sellers = await _context.Users.Where(u => u.Role == UserRole.Seller).ToListAsync();
            return View(sellers);
        }

        // View Products
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products.Include(p => p.Seller).ToListAsync();
            return View(products);
        }

        // View Orders
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.Buyer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToListAsync();
            return View(orders);
        }
    }
}

        