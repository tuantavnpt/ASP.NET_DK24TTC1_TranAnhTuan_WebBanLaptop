using LaptopStore.Data;
using LaptopStore.Models;
using Microsoft.AspNetCore.Identity;

namespace LaptopStore.Utilities
{
    public class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Đảm bảo database đã được tạo
            context.Database.EnsureCreated();

            // --- TẠO DỮ LIỆU CHỈ KHI DATABASE TRỐNG RỖNG ---
            if (context.Products.Any())
            {
                return; // Database đã có dữ liệu, không làm gì cả
            }

            // 1. Tạo Danh mục
            var categories = new Category[]
            {
                new Category{Name="Laptop Gaming"},
                new Category{Name="Laptop Văn phòng"},
                new Category{Name="Laptop Đồ họa"},
                new Category{Name="Macbook"},
            };
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();

            // 2. Tạo Thương hiệu
            var brands = new Brand[]
            {
                new Brand{Name="Dell", LogoUrl="https://upload.wikimedia.org/wikipedia/commons/4/48/Dell_Logo.svg"},
                new Brand{Name="Asus", LogoUrl="https://upload.wikimedia.org/wikipedia/commons/2/2e/ASUS_Logo.svg"},
                new Brand{Name="HP", LogoUrl="https://upload.wikimedia.org/wikipedia/commons/a/ad/HP_logo_2012.svg"},
                new Brand{Name="Lenovo", LogoUrl="https://upload.wikimedia.org/wikipedia/commons/0/03/Lenovo_Global_Corporate_Logo.png"},
            };
            context.Brands.AddRange(brands);
            await context.SaveChangesAsync();

            // 3. Tạo Sản phẩm mẫu
            var products = new Product[]
            {
                new Product{Name="Dell Alienware 16", Price=40390000, OldPrice=49990000, ImageUrl="https://laptopeworld.com/wp-content/uploads/2023/11/dell-alienware-m16-r1-gaming-laptop-price-in-nepal-1.jpg", Cpu="Intel Core 7", Ram="32GB", Storage="1TB SSD", Screen="16 inch QHD+", CategoryId=1, BrandId=1, ProductState="Mới 100%", StockStatus="Còn hàng", Warranty="12 Tháng", CpuDetail="Intel Core 7 240H", RamDetail="32GB DDR5", StorageDetail="1TB SSD NVMe", GpuDetail="NVIDIA RTX 4060", ScreenDetail="16 inch QHD+ 240Hz", OperatingSystemDetail="Windows 11"},
                new Product{Name="Asus Zenbook 14", Price=25990000, ImageUrl="https://dlcdnwebimgs.asus.com/gain/c129296a-025a-45e1-8893-95d2d3a4a6c9/w800", Cpu="Intel Core Ultra 5", Ram="16GB", Storage="512GB SSD", Screen="14 inch OLED", CategoryId=2, BrandId=2, ProductState="Mới 100%", StockStatus="Còn hàng", Warranty="12 Tháng", CpuDetail="Intel Core Ultra 5 125H", RamDetail="16GB LPDDR5X", StorageDetail="512GB SSD NVMe", GpuDetail="Intel Arc Graphics", ScreenDetail="14 inch OLED 2.8K", OperatingSystemDetail="Windows 11"},
            };
            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            // 4. Tạo Admin
            string adminRoleName = "Admin";
            string adminEmail = "anhthi01@gmail.com";
            if (!await roleManager.RoleExistsAsync(adminRoleName))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRoleName));
            }
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new AppUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                await userManager.CreateAsync(adminUser, "Admin@123");
                await userManager.AddToRoleAsync(adminUser, adminRoleName);
            }
        }
    }
}
