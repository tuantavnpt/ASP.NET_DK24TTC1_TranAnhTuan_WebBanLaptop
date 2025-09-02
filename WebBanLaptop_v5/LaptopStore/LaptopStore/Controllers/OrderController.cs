using LaptopStore.Data;
using LaptopStore.Models;
using LaptopStore.Models.ViewModels; // <-- Thêm dòng này
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace LaptopStore.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private const string CartSessionKey = "MyCart";
        // GET: /Order/Index (Admin)
        [Authorize(Roles = "Admin")] // Chỉ những ai có vai trò "Admin" mới được vào
        public async Task<IActionResult> Index()
        {
            var allOrders = await _context.Orders
                                          .Include(o => o.User) // Lấy kèm thông tin người dùng
                                          .OrderByDescending(o => o.OrderDate)
                                          .ToListAsync();
            return View(allOrders);
        }

        public OrderController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Hiển thị form checkout
        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (cart.Count == 0) return RedirectToAction("Index", "Home");

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(item => item.Total);

            // Trả về View với một "tờ đơn" trống
            return View(new CheckoutViewModel());
        }

        // POST: Nhận dữ liệu từ "tờ đơn" và xử lý
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel checkoutViewModel)
        {
            var cart = GetCartItems();
            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(item => item.Total);

            if (ModelState.IsValid) // Bây giờ ModelState sẽ hợp lệ
            {
                // Tạo một đơn hàng thật sự từ "tờ đơn"
                var order = new Order
                {
                    UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                    OrderDate = DateTime.Now,
                    TotalAmount = cart.Sum(item => item.Total),
                    Status = "Đang xử lý",
                    // Lấy thông tin từ ViewModel
                    CustomerName = checkoutViewModel.CustomerName,
                    ShippingAddress = checkoutViewModel.ShippingAddress,
                    PhoneNumber = checkoutViewModel.PhoneNumber
                };

                foreach (var item in cart)
                {
                    order.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    });
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                HttpContext.Session.Remove(CartSessionKey);

                return RedirectToAction("OrderComplete", new { orderId = order.Id });
            }

            // Nếu có lỗi, hiển thị lại form
            return View(checkoutViewModel);
        }

        public IActionResult OrderComplete(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }

        private List<CartItem> GetCartItems()
        {
            var session = HttpContext.Session.GetString(CartSessionKey);
            return session == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(session);
        }
    }
}
