using Microsoft.AspNetCore.Mvc;
using shopping_TTDN.Models;
using shopping_TTDN.Respository;
using shopping_TTDN.Models.ViewModels;
using System.Text.Json;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace shopping_TTDN.Controllers
{
    public class CartController : Controller
    {
        private readonly DataContext _dataContext;

        public CartController(DataContext context)
        {
            _dataContext = context;
        }

        // 1. HIỂN THỊ GIỎ HÀNG
        public IActionResult Index()
        {
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            CartItemViewModel cartVM = new()
            {
                CartItems = cartItems,
                GrandTotal = cartItems.Sum(x => x.Quantity * x.Price)
            };

            // Đã sửa lỗi: Trả cartVM ra View để View có dữ liệu hiển thị
            return View(cartVM);
        }

        // 2. THÊM SẢN PHẨM VÀO GIỎ
        // THAY THẾ HÀM ADD CŨ BẰNG HÀM NÀY
        public async Task<IActionResult> Add(int id) // Đổi long thành int, Id thành id
        {
            // 1. Kiểm tra xem có nhận được ID từ View không
            if (id <= 0)
            {
                return BadRequest("LỖI: ID sản phẩm gửi lên bị trống hoặc bằng 0. Hãy kiểm tra lại nút Thêm vào giỏ hàng!");
            }

            // 2. Tìm sản phẩm trong Database
            ProductModel product = await _dataContext.Products.FindAsync(id);

            if (product == null)
            {
                return BadRequest($"LỖI: Đã nhận được ID = {id} nhưng không tìm thấy sản phẩm này trong Database (Có thể ID này không tồn tại)!");
            }

            // 3. Thêm vào giỏ hàng
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            CartItemModel cartItem = cart.FirstOrDefault(c => c.ProductId == id);

            if (cartItem == null)
            {
                cart.Add(new CartItemModel
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    Image = product.Image
                });
            }
            else
            {
                cartItem.Quantity += 1;
            }

            HttpContext.Session.SetJson("Cart", cart);
            TempData["success"] = "Đã thêm sản phẩm vào giỏ hàng thành công!";

            return Redirect(Request.Headers["Referer"].ToString());
        }
        // 3. TĂNG SỐ LƯỢNG 1 SẢN PHẨM
        public IActionResult Increase(long Id)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart");
            CartItemModel cartItem = cart.Where(c => c.ProductId == Id).FirstOrDefault();

            if (cartItem != null)
            {
                cartItem.Quantity += 1;
                HttpContext.Session.SetJson("Cart", cart);
            }

            return RedirectToAction("Index");
        }

        // 4. GIẢM SỐ LƯỢNG 1 SẢN PHẨM
        public IActionResult Decrease(long Id)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart");
            CartItemModel cartItem = cart.Where(c => c.ProductId == Id).FirstOrDefault();

            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity -= 1;
                }
                else
                {
                    // Nếu số lượng tụt xuống 0 thì xóa luôn khỏi giỏ
                    cart.RemoveAll(p => p.ProductId == Id);
                }
            }

            // Nếu giỏ hàng trống thì xóa Session luôn
            if (cart.Count == 0)
            {
                HttpContext.Session.Remove("Cart");
            }
            else
            {
                HttpContext.Session.SetJson("Cart", cart);
            }

            return RedirectToAction("Index");
        }

        // 5. XÓA 1 SẢN PHẨM KHỎI GIỎ
        public IActionResult Remove(long Id)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart");
            cart.RemoveAll(p => p.ProductId == Id);

            if (cart.Count == 0)
            {
                HttpContext.Session.Remove("Cart");
            }
            else
            {
                HttpContext.Session.SetJson("Cart", cart);
            }

            TempData["success"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            return RedirectToAction("Index");
        }

        // 6. LÀM SẠCH GIỎ HÀNG (XÓA TẤT CẢ)
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("Cart");
            TempData["success"] = "Đã xóa toàn bộ giỏ hàng.";
            return RedirectToAction("Index");
        }

        // 7. CHUYỂN HƯỚNG SANG TRANG THANH TOÁN
        public IActionResult Checkout()
        {
            return View("~/Views/Checkout/Index.cshtml");
        }
    }
}