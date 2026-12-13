using Microsoft.AspNetCore.Mvc;
using Shop.Models;
using System.ComponentModel;

namespace Shop.Controllers
{
    public class ProductsController : Controller
    {
        private List<Product> products = new List<Product>()
{
    new Product()
    {
        Id = 1,
        Name = "Sofa",
        Price = 15000,
        Category = "Living Room",
        Description = "A comfortable modern sofa with soft cushions and an elegant design, perfect for your living room."
    },

    new Product()
    {
        Id = 2,
        Name = "Dining Table",
        Price = 12000,
        Category = "Dining Room",
        Description = "A stylish wooden dining table with a strong structure, suitable for family meals and gatherings."
    },

    new Product()
    {
        Id = 3,
        Name = "Bed",
        Price = 18000,
        Category = "Bedroom",
        Description = "A modern and comfortable bed with a durable frame, designed to provide a relaxing sleeping experience."
    },

    new Product()
    {
        Id = 4,
        Name = "Wardrobe",
        Price = 10000,
        Category = "Bedroom",
        Description = "A spacious wardrobe with multiple compartments, ideal for organizing clothes and personal belongings."
    },

    new Product()
    {
        Id = 5,
        Name = "Office Chair",
        Price = 3500,
        Category = "Office Furniture",
        Description = "An ergonomic office chair with comfortable seating, designed for long working and studying hours."
    }
};
        public IActionResult Index(string? search,string?category)
        {
            ViewBag.Categories = products.Select(p => p.Category).Distinct().ToList();
            if (!string.IsNullOrWhiteSpace(search)&& !string.IsNullOrWhiteSpace(category))
            {
                var items = products.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) &&p.Category==category);
                return View(items);
            }
            else if (!string.IsNullOrWhiteSpace(search))
            {
                var items = products.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
                return View(items);
            }
            else if (!string.IsNullOrWhiteSpace(category)){
                var items = products.Where(p => p.Category == category);
                return View(items);
            }
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var product = products.Find(p=>p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }
    }
}
