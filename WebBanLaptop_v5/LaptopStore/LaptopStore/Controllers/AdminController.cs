using LaptopStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace LaptopStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CĂN PHÒNG 1: BÁO CÁO THỐNG KÊ
        public async Task<IActionResult> Dashboard(DateTime? startDate, DateTime? endDate, int? brandId, int? categoryId)
        {
            // --- Thiết lập giá trị mặc định ---
            endDate ??= DateTime.Now;
            startDate ??= endDate.Value.AddDays(-30);

            // --- Gửi dữ liệu cho bộ lọc trên View ---
            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
            ViewBag.SelectedBrand = brandId;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.Brands = await _context.Brands.OrderBy(b => b.Name).ToListAsync();
            ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

            // --- Xây dựng câu truy vấn lọc ---
            var ordersQuery = _context.Orders
                                      .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate);

            if (brandId.HasValue && brandId > 0)
            {
                ordersQuery = ordersQuery.Where(o => o.OrderDetails.Any(od => od.Product.BrandId == brandId.Value));
            }

            if (categoryId.HasValue && categoryId > 0)
            {
                ordersQuery = ordersQuery.Where(o => o.OrderDetails.Any(od => od.Product.CategoryId == categoryId.Value));
            }

            // --- Lấy kết quả và tính toán ---
            var detailedOrders = await ordersQuery
                                        .Include(o => o.User)
                                        .OrderByDescending(o => o.OrderDate)
                                        .ToListAsync();

            ViewBag.TotalRevenue = detailedOrders.Sum(o => o.TotalAmount);
            ViewBag.TotalOrders = detailedOrders.Count();
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();

            return View(detailedOrders);
        }

        // CĂN PHÒNG 2: DANH SÁCH ĐƠN HÀNG
        public async Task<IActionResult> OrderList()
        {
            var allOrders = await _context.Orders
                                          .Include(o => o.User)
                                          .OrderByDescending(o => o.OrderDate)
                                          .ToListAsync();
            return View(allOrders);
        }

        // CĂN PHÒNG 3: CHI TIẾT ĐƠN HÀNG
        public async Task<IActionResult> OrderDetail(int id)
        {
            var order = await _context.Orders
                                      .Include(o => o.User)
                                      .Include(o => o.OrderDetails)
                                      .ThenInclude(od => od.Product)
                                      .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // CĂN PHÒNG 4: CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("OrderDetail", new { id = orderId });
        }
    }
}
