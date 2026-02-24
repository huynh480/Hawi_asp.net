using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shopping_TTDN.Respository;
using System.Linq;
using System.Threading.Tasks;

namespace shopping_TTDN.Controllers
{
    public class ProductController : Controller
    {
        private readonly DataContext _context;

        public ProductController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Action xem chi tiết sách
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0) return RedirectToAction("Index", "Home");

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Publisher)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            // Code lấy các sách liên quan (cùng danh mục)
            var relatedProducts = await _context.Products
                .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id)
                .Take(4) // Lấy 4 cuốn
                .ToListAsync();

            ViewBag.RelatedProducts = relatedProducts;

            return View(product);
        }
    }
}