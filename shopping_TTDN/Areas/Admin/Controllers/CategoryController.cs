using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using shopping_TTDN.Models;
using shopping_TTDN.Respository;

namespace shopping_TTDN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly DataContext _dataContext;

        public CategoryController(DataContext context)
        {
            _dataContext = context;
        }

        // 1. HIỂN THỊ DANH SÁCH DANH MỤC
        public async Task<IActionResult> Index()
        {
            var categories = await _dataContext.Categories
                .OrderByDescending(c => c.Id)
                .ToListAsync();
            return View(categories);
        }

        // 2. FORM THÊM MỚI (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 3. XỬ LÝ LƯU THÊM MỚI (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryModel category)
        {
            try
            {
                if (category == null)
                    throw new Exception("Dữ liệu danh mục không hợp lệ");

                // Kiểm tra slug không trùng
                var existingSlug = await _dataContext.Categories
                    .FirstOrDefaultAsync(c => c.Slug == category.Slug);
                if (existingSlug != null)
                    throw new Exception("Slug này đã tồn tại");

                _dataContext.Add(category);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Thêm danh mục mới thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi: " + ex.Message;
            }

            return View(category);
        }

        // 4. FORM SỬA (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _dataContext.Categories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // 5. XỬ LÝ LƯU CHỈNH SỬA (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryModel category)
        {
            if (id != category.Id) return BadRequest();

            try
            {
                var existingCategory = await _dataContext.Categories.FindAsync(id);
                if (existingCategory == null) return NotFound();

                // Kiểm tra slug không trùng (ngoại trừ chính nó)
                var duplicateSlug = await _dataContext.Categories
                    .FirstOrDefaultAsync(c => c.Slug == category.Slug && c.Id != id);
                if (duplicateSlug != null)
                    throw new Exception("Slug này đã tồn tại");

                existingCategory.Name = category.Name;
                existingCategory.Description = category.Description;
                existingCategory.Slug = category.Slug;
                existingCategory.Status = category.Status;

                _dataContext.Update(existingCategory);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Cập nhật danh mục thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi: " + ex.Message;
            }

            return View(category);
        }

        // 6. XÓA DANH MỤC
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var category = await _dataContext.Categories.FindAsync(id);
                if (category == null) return NotFound();

                // Kiểm tra xem có sản phẩm nào dùng danh mục này không
                var productsInCategory = await _dataContext.Products
                    .CountAsync(p => p.CategoryId == id);

                if (productsInCategory > 0)
                    throw new Exception($"Không thể xóa danh mục này vì còn {productsInCategory} sản phẩm");

                _dataContext.Categories.Remove(category);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Đã xóa danh mục!";
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
