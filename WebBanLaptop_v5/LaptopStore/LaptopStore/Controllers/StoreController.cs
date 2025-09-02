using LaptopStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LaptopStore.Controllers
{
    public class StoreController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StoreController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId, int? brandId, string priceRange, string sortOrder)
        {
            var products = _context.Products.Include(p => p.Category).Include(p => p.Brand).AsQueryable();

            // Lọc theo Danh mục
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value);
            }

            // Lọc theo Thương hiệu
            if (brandId.HasValue)
            {
                products = products.Where(p => p.BrandId == brandId.Value);
            }

            // Lọc theo Khoảng giá
            if (!string.IsNullOrEmpty(priceRange))
            {
                switch (priceRange)
                {
                    case "duoi-15": products = products.Where(p => p.Price < 15000000); break;
                    case "15-25": products = products.Where(p => p.Price >= 15000000 && p.Price <= 25000000); break;
                    case "tren-25": products = products.Where(p => p.Price > 25000000); break;
                }
            }

            // Sắp xếp
            switch (sortOrder)
            {
                case "price_asc": products = products.OrderBy(p => p.Price); break;
                case "price_desc": products = products.OrderByDescending(p => p.Price); break;
                default: products = products.OrderByDescending(p => p.Id); break; // Mặc định: Mới nhất
            }

            // Lấy danh sách danh mục và thương hiệu để hiển thị trên trang Store
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Brands = await _context.Brands.ToListAsync();

            return View(await products.ToListAsync());
        }
    }
}
