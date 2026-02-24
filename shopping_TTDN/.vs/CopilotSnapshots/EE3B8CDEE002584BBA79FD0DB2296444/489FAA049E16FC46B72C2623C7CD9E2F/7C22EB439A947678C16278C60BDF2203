using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shopping_TTDN.Models;
using shopping_TTDN.Respository;

namespace shopping_TTDN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PublisherController : Controller
    {
        private readonly DataContext _dataContext;

        public PublisherController(DataContext context)
        {
            _dataContext = context;
        }

        // 1. HIỂN THỊ DANH SÁCH NHÀ XUẤT BẢN
        public async Task<IActionResult> Index()
        {
            var publishers = await _dataContext.Publishers
                .OrderByDescending(p => p.Id)
                .ToListAsync();
            return View(publishers);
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
        public async Task<IActionResult> Create(PublisherModel publisher)
        {
            try
            {
                if (publisher == null)
                    throw new Exception("Dữ liệu nhà xuất bản không hợp lệ");

                // Kiểm tra slug không trùng
                var existingSlug = await _dataContext.Publishers
                    .FirstOrDefaultAsync(p => p.Slug == publisher.Slug);
                if (existingSlug != null)
                    throw new Exception("Slug này đã tồn tại");

                _dataContext.Add(publisher);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Thêm nhà xuất bản mới thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi: " + ex.Message;
            }

            return View(publisher);
        }

        // 4. FORM SỬA (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var publisher = await _dataContext.Publishers.FindAsync(id);
            if (publisher == null) return NotFound();
            return View(publisher);
        }

        // 5. XỬ LÝ LƯU CHỈNH SỬA (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PublisherModel publisher)
        {
            if (id != publisher.Id) return BadRequest();

            try
            {
                var existingPublisher = await _dataContext.Publishers.FindAsync(id);
                if (existingPublisher == null) return NotFound();

                // Kiểm tra slug không trùng (ngoại trừ chính nó)
                var duplicateSlug = await _dataContext.Publishers
                    .FirstOrDefaultAsync(p => p.Slug == publisher.Slug && p.Id != id);
                if (duplicateSlug != null)
                    throw new Exception("Slug này đã tồn tại");

                existingPublisher.Name = publisher.Name;
                existingPublisher.Description = publisher.Description;
                existingPublisher.Slug = publisher.Slug;
                existingPublisher.Status = publisher.Status;

                _dataContext.Update(existingPublisher);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Cập nhật nhà xuất bản thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi: " + ex.Message;
            }

            return View(publisher);
        }

        // 6. XÓA NHÀ XUẤT BẢN
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var publisher = await _dataContext.Publishers.FindAsync(id);
                if (publisher == null) return NotFound();

                // Kiểm tra xem có sản phẩm nào dùng nhà xuất bản này không
                var productsInPublisher = await _dataContext.Products
                    .CountAsync(p => p.PublisherId == id);

                if (productsInPublisher > 0)
                    throw new Exception($"Không thể xóa nhà xuất bản này vì còn {productsInPublisher} sản phẩm");

                _dataContext.Publishers.Remove(publisher);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Đã xóa nhà xuất bản!";
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
