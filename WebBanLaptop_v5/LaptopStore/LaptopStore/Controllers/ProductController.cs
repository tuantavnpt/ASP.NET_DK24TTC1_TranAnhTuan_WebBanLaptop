using LaptopStore.Data;
using LaptopStore.Models;
using LaptopStore.Models.ViewModels; // Quan trọng: Sử dụng ViewModel
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Cần cho SelectListItem
using Microsoft.EntityFrameworkCore;

namespace LaptopStore.Controllers
{
    [Authorize(Roles = "Admin")] // Yêu cầu vai trò Admin cho toàn bộ Controller
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Product
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Include(p => p.Category).Include(p => p.Brand).ToListAsync();
            return View(products);
        }

        // GET: /Product/Details/5
        [AllowAnonymous] // Cho phép tất cả mọi người xem chi tiết sản phẩm
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: /Product/Create
        public IActionResult Create()
        {
            // Tạo ViewModel để chứa dữ liệu cho form
            var viewModel = new ProductFormViewModel
            {
                // Đổ danh sách lựa chọn cho dropdowns
                Categories = _context.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }),
                Brands = _context.Brands.Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name })
            };
            return View(viewModel);
        }

        // POST: /Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Chuyển dữ liệu từ ViewModel sang Model Product thật
                var product = new Product
                {
                    Name = viewModel.Name,
                    Price = viewModel.Price,
                    OldPrice = viewModel.OldPrice,
                    ImageUrl = viewModel.ImageUrl,
                    Cpu = viewModel.Cpu,
                    Ram = viewModel.Ram,
                    Storage = viewModel.Storage,
                    Screen = viewModel.Screen,
                    ProductState = viewModel.ProductState,
                    StockStatus = viewModel.StockStatus,
                    Warranty = viewModel.Warranty,
                    CpuDetail = viewModel.CpuDetail,
                    RamDetail = viewModel.RamDetail,
                    StorageDetail = viewModel.StorageDetail,
                    GpuDetail = viewModel.GpuDetail,
                    ScreenDetail = viewModel.ScreenDetail,
                    OperatingSystemDetail = viewModel.OperatingSystemDetail,
                    CategoryId = viewModel.CategoryId,
                    BrandId = viewModel.BrandId
                };

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Nếu có lỗi, đổ lại danh sách cho dropdown và hiển thị lại form
            viewModel.Categories = _context.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
            viewModel.Brands = _context.Brands.Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name });
            return View(viewModel);
        }

        // GET: /Product/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            // Tạo ViewModel và đổ dữ liệu từ sản phẩm hiện tại vào
            var viewModel = new ProductFormViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                OldPrice = product.OldPrice,
                ImageUrl = product.ImageUrl,
                Cpu = product.Cpu,
                Ram = product.Ram,
                Storage = product.Storage,
                Screen = product.Screen,
                ProductState = product.ProductState,
                StockStatus = product.StockStatus,
                Warranty = product.Warranty,
                CpuDetail = product.CpuDetail,
                RamDetail = product.RamDetail,
                StorageDetail = product.StorageDetail,
                GpuDetail = product.GpuDetail,
                ScreenDetail = product.ScreenDetail,
                OperatingSystemDetail = product.OperatingSystemDetail,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                Categories = _context.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }),
                Brands = _context.Brands.Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name })
            };

            return View(viewModel);
        }

        // POST: /Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductFormViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Tìm sản phẩm gốc trong database
                    var productInDb = await _context.Products.FindAsync(id);
                    if (productInDb == null) return NotFound();

                    // Cập nhật dữ liệu từ ViewModel sang sản phẩm gốc
                    productInDb.Name = viewModel.Name;
                    productInDb.Price = viewModel.Price;
                    productInDb.OldPrice = viewModel.OldPrice;
                    productInDb.ImageUrl = viewModel.ImageUrl;
                    productInDb.Cpu = viewModel.Cpu;
                    productInDb.Ram = viewModel.Ram;
                    productInDb.Storage = viewModel.Storage;
                    productInDb.Screen = viewModel.Screen;
                    productInDb.ProductState = viewModel.ProductState;
                    productInDb.StockStatus = viewModel.StockStatus;
                    productInDb.Warranty = viewModel.Warranty;
                    productInDb.CpuDetail = viewModel.CpuDetail;
                    productInDb.RamDetail = viewModel.RamDetail;
                    productInDb.StorageDetail = viewModel.StorageDetail;
                    productInDb.GpuDetail = viewModel.GpuDetail;
                    productInDb.ScreenDetail = viewModel.ScreenDetail;
                    productInDb.OperatingSystemDetail = viewModel.OperatingSystemDetail;
                    productInDb.CategoryId = viewModel.CategoryId;
                    productInDb.BrandId = viewModel.BrandId;

                    _context.Update(productInDb);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == viewModel.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            viewModel.Categories = _context.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
            viewModel.Brands = _context.Brands.Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name });
            return View(viewModel);
        }

        // GET: /Product/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: /Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
