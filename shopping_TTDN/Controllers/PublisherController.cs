using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shopping_TTDN.Models;
using shopping_TTDN.Respository;
using System;

namespace shopping_TTDN.Controllers
{
    public class PublisherController : Controller
    {
       
        private readonly DataContext _context;
        public PublisherController(DataContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string slug = "")
        {
            // 1. Tìm NXB theo Slug
            PublisherModel publisher = _context.Publishers.Where(p => p.Slug == slug).FirstOrDefault();

            if (publisher == null) return RedirectToAction("Index", "Home");

            // 2. Lấy sách thuộc NXB đó
            var productsByPublisher = _context.Products
                .Where(p => p.PublisherId == publisher.Id)
                .Include(p => p.Category)
                .Include(p => p.Publisher);

            ViewBag.CurrentPublisher = publisher.Name;

            return View(await productsByPublisher.ToListAsync());
        }
    }
}
