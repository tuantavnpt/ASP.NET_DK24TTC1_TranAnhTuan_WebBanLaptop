using LaptopStore.Models;

namespace LaptopStore.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Product> Products { get; set; }
        public List<Category> Categories { get; set; }
        public List<Brand> Brands { get; set; }
       
        public List<BannerViewModel> Banners { get; set; } = new List<BannerViewModel>();
        
    }
}
