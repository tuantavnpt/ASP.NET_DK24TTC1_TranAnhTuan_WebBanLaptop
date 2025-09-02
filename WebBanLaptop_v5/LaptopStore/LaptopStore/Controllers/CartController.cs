using LaptopStore.Data;
using LaptopStore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text.Json; // Thư viện để làm việc với JSON

namespace LaptopStore.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "MyCart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Action để hiển thị trang giỏ hàng
        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        // Action để thêm sản phẩm vào giỏ
        public IActionResult AddToCart(int productId)
        {
            var product = _context.Products.Find(productId);
            if (product == null)
            {
                return NotFound(); // Không tìm thấy sản phẩm
            }

            var cart = GetCartItems();
            var cartItem = cart.Find(p => p.ProductId == productId);

            if (cartItem != null)
            {
                // Nếu sản phẩm đã có trong giỏ, tăng số lượng
                cartItem.Quantity++;
            }
            else
            {
                // Nếu chưa có, thêm mới vào giỏ
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    ImageUrl = product.ImageUrl
                });
            }

            SaveCartSession(cart); // Lưu giỏ hàng vào Session
            return RedirectToAction("Index"); // Chuyển đến trang giỏ hàng
        }

        // --- CÁC HÀM HỖ TRỢ ---

        // Hàm để lấy giỏ hàng từ Session
        private List<CartItem> GetCartItems()
        {
            var session = HttpContext.Session.GetString(CartSessionKey);
            if (session == null)
            {
                return new List<CartItem>(); // Nếu chưa có giỏ hàng, tạo mới
            }
            return JsonSerializer.Deserialize<List<CartItem>>(session);
        }

        // Hàm để lưu giỏ hàng vào Session
        private void SaveCartSession(List<CartItem> cart)
        {
            var session = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, session);
        }

        
        // Action để xóa một sản phẩm khỏi giỏ
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartItems();
            var cartItem = cart.Find(p => p.ProductId == productId);

            if (cartItem != null)
            {
                cart.Remove(cartItem); // Xóa khỏi danh sách
            }

            SaveCartSession(cart); // Lưu lại giỏ hàng mới
            return RedirectToAction("Index");
        }

        // Action để tăng số lượng
        public IActionResult AddOne(int productId)
        {
            var cart = GetCartItems();
            var cartItem = cart.Find(p => p.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity++;
            }
            SaveCartSession(cart);
            return RedirectToAction("Index");
        }

        // Action để giảm số lượng
        public IActionResult RemoveOne(int productId)
        {
            var cart = GetCartItems();
            var cartItem = cart.Find(p => p.ProductId == productId);

            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity--; // Chỉ giảm nếu số lượng > 1
                }
                else
                {
                    cart.Remove(cartItem); // Nếu số lượng là 1, xóa luôn sản phẩm
                }
            }
            SaveCartSession(cart);
            return RedirectToAction("Index");
        }

    }
}
