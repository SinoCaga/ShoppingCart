using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingCart.Data;

namespace ShoppingCart.Controllers
{
    public class AdminController : Controller
    {
        
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            
            _context = context;
        }

        public IActionResult Index()
        {
            if(HttpContext.Session.GetString("Admin") != "true")
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .ToList();

            var totalOrders = orders.Count;
            var totalRevenue = orders.Sum(o => o.TotalAmount);

            var pending = orders.Count(o => o.Status == "Pending");
            var processing = orders.Count(o => o.Status == "Processing");
            var completed = orders.Count(o => o.Status == "Completed");

            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.Pending = pending;
            ViewBag.Processing = processing;
            ViewBag.Completed = completed;

            ViewBag.RecentOrders = orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToList();

            return View();
        }
    }
}