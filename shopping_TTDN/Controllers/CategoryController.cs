using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.EntityFrameworkCore;
using shopping_TTDN.Models;
using shopping_TTDN.Respository;
using System;

namespace shopping_TTDN.Controllers
{
    public class CategoryController : Controller
    {
        
        private readonly DataContext _context;
        public CategoryController(DataContext context)
        {
            _context = context;
        }

        // URL sẽ dạng: /Category/Index?slug=tieu-thuyet
        public async Task<IActionResult> Index(string slug = "")
        {
            // 1. Tìm danh mục dựa theo Slug
            CategoryModel category = _context.Categories.Where(c => c.Slug == slug).FirstOrDefault();

            if (category == null) return RedirectToAction("Index", "Home");

            // 2. Lấy danh sách sản phẩm thuộc danh mục đó
            var productsByCategory = _context.Products
                .Where(p => p.CategoryId == category.Id)
                .Include(p => p.Category)
                .Include(p => p.Publisher); // Đổi từ Brand -> Publisher nếu đã sửa model

            // Gửi tên danh mục sang View để hiển thị tiêu đề
            ViewBag.CurrentCategory = category.Name;

            return View(await productsByCategory.ToListAsync());
        }
    }
}

