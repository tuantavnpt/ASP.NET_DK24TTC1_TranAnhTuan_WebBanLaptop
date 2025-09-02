using LaptopStore.Data;
using LaptopStore.Models;
using LaptopStore.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace LaptopStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Action này xử lý trang chủ
        
        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                Products = await _context.Products.ToListAsync(),
                Categories = await _context.Categories.ToListAsync(),
                Brands = await _context.Brands.ToListAsync(),
                // TẠO BANNER VỚI CẢ ẢNH VÀ LINK
                Banners = new List<BannerViewModel>
        {
            new BannerViewModel
            {
                ImageUrl = "https://placehold.co/1200x300/d90429/white?text=KHUYẾN+MÃI+KHỦNG",
                // Link này sẽ lọc ra các sản phẩm có giá dưới 15 triệu
                LinkUrl = Url.Action("Index", "Store", new { priceRange = "duoi-15" }) ?? "#"
            },
            new BannerViewModel
            {
                ImageUrl = "https://placehold.co/1200x300/2b2d42/white?text=LAPTOP+GAMING+MỚI",
                // Link này sẽ lọc ra các sản phẩm thuộc danh mục "Laptop Gaming" (giả sử có Id = 1)
                LinkUrl = Url.Action("Index", "Store", new { categoryId = 1 }) ?? "#"
            }
        }
            };
            return View(viewModel);
        }

   
        // GET: /Home/About
        public IActionResult About()
        {
            return View();
        }

        // Action này xử lý trang kết quả tìm kiếm
        public async Task<IActionResult> Search(string query)
        {
            ViewData["SearchQuery"] = query;

            var products = new List<Product>();

            if (!string.IsNullOrEmpty(query))
            {
                products = await _context.Products
                                         .Where(p => p.Name.ToLower().Contains(query.ToLower()))
                                         .ToListAsync();
            }

            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
