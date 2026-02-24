using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using shopping_TTDN.Models;
using shopping_TTDN.Respository;
using System.IO;

namespace shopping_TTDN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly DataContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(DataContext context, IWebHostEnvironment webHostEnvironment)
        {
            _dataContext = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. HIỂN THỊ DANH SÁCH
        public async Task<IActionResult> Index()
        {
            var products = await _dataContext.Products
                .Include(p => p.Category)
                .Include(p => p.Publisher) // Đã dùng Publisher thay vì Brand
                .OrderByDescending(p => p.Id)
                .ToListAsync();
            return View(products);
        }

        // 2. FORM THÊM MỚI (GET)
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_dataContext.Categories, "Id", "Name");
            ViewBag.Publishers = new SelectList(_dataContext.Publishers, "Id", "Name");
            return View();
        }

        // XỬ LÝ LƯU THÊM MỚI (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductModel product, IFormFile ImageUpload)
        {
            try
            {
                // Xóa validation errors nếu có
                if (!ModelState.IsValid)
                {
                    ModelState.Clear();
                }

                // Xử lý ảnh
                if (ImageUpload != null && ImageUpload.Length > 0)
                {
                    string uploadsDir = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);

                    string imageName = Guid.NewGuid().ToString() + "_" + ImageUpload.FileName;
                    string filePath = Path.Combine(uploadsDir, imageName);

                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageUpload.CopyToAsync(fs);
                    }
                    product.Image = imageName;
                }
                else
                {
                    product.Image = "noimage.jpg"; // Nếu quên chọn ảnh thì dùng ảnh mặc định
                }

                // Lưu vào database
                _dataContext.Add(product);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Thêm sách mới thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi: " + (ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            }

            // Nếu lưu thất bại thì load lại giao diện
            ViewBag.Categories = new SelectList(_dataContext.Categories, "Id", "Name", product.CategoryId);
            ViewBag.Publishers = new SelectList(_dataContext.Publishers, "Id", "Name", product.PublisherId);
            return View(product);
        }
        // XỬ LÝ LƯU CHỈNH SỬA (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductModel product, IFormFile ImageUpload)
        {
            if (id != product.Id) return BadRequest();

            try
            {
                var existingProduct = await _dataContext.Products.FindAsync(id);
                if (existingProduct == null) return NotFound();

                // Cập nhật thông tin
                existingProduct.Name = product.Name;
                existingProduct.Author = product.Author;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                existingProduct.Slug = product.Slug;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.PublisherId = product.PublisherId;

                // Xử lý ảnh nếu có
                if (ImageUpload != null && ImageUpload.Length > 0)
                {
                    string uploadsDir = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);

                    string imageName = Guid.NewGuid().ToString() + "_" + ImageUpload.FileName;
                    string filePath = Path.Combine(uploadsDir, imageName);

                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageUpload.CopyToAsync(fs);
                    }
                    existingProduct.Image = imageName;
                }

                _dataContext.Update(existingProduct);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Cập nhật thông tin sách thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi: " + (ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            }

            ViewBag.Categories = new SelectList(_dataContext.Categories, "Id", "Name", product.CategoryId);
            ViewBag.Publishers = new SelectList(_dataContext.Publishers, "Id", "Name", product.PublisherId);
            return View(product);
        }
        // 4. FORM SỬA (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ProductModel product = await _dataContext.Products.FindAsync(id);
            if (product == null) return NotFound();

            ViewBag.Categories = new SelectList(_dataContext.Categories, "Id", "Name", product.CategoryId);
            ViewBag.Publishers = new SelectList(_dataContext.Publishers, "Id", "Name", product.PublisherId);
            return View(product);
        }

      
        // 6. XÓA SẢN PHẨM (GET - Dùng trực tiếp từ nút Xóa)
        public async Task<IActionResult> Delete(int id)
        {
            ProductModel product = await _dataContext.Products.FindAsync(id);
            if (product != null)
            {
                _dataContext.Products.Remove(product);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Đã xóa sách khỏi hệ thống!";
            }
            return RedirectToAction("Index");
        }
    }
}