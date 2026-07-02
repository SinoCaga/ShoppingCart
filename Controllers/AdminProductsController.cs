using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Data;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers
{
    public class AdminProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if(HttpContext.Session.GetString("Admin") != "true")
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            var products = _context.Products.ToList();
            return View(products);
        }

        public IActionResult Create()
        {
            if(HttpContext.Session.GetString("Admin") != "true")
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if(HttpContext.Session.GetString("Admin") != "true")
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(product);
        }

        public IActionResult Edit(int id)
        {
            if(HttpContext.Session.GetString("Admin") != "true")
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if(HttpContext.Session.GetString("Admin") != "true")
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            var existing = _context.Products.FirstOrDefault(p => p.Id == product.Id);

            if (existing == null)
                return NotFound();

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.ImageUrl = product.ImageUrl;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            if(HttpContext.Session.GetString("Admin") != "true")
            {
                return RedirectToAction("Login", "AdminAuth");
            }
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}