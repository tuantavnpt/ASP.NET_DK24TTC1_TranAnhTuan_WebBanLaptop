using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaptopStore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0.")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        [Display(Name = "Giá cũ (tùy chọn)")]
        public decimal? OldPrice { get; set; }

        [Display(Name = "Đường dẫn hình ảnh")]
        public string? ImageUrl { get; set; }

        [Display(Name = "CPU (Tóm tắt)")]
        public string? Cpu { get; set; }

        [Display(Name = "RAM (Tóm tắt)")]
        public string? Ram { get; set; }

        [Display(Name = "Ổ cứng (Tóm tắt)")]
        public string? Storage { get; set; }

        [Display(Name = "Màn hình (Tóm tắt)")]
        public string? Screen { get; set; }

        [Display(Name = "Tình trạng sản phẩm")]
        public string? ProductState { get; set; }

        [Display(Name = "Tình trạng kho")]
        public string? StockStatus { get; set; }

        [Display(Name = "Bảo hành")]
        public string? Warranty { get; set; }

        [Display(Name = "CPU (Chi tiết)")]
        public string? CpuDetail { get; set; }

        [Display(Name = "RAM (Chi tiết)")]
        public string? RamDetail { get; set; }

        [Display(Name = "Ổ cứng (Chi tiết)")]
        public string? StorageDetail { get; set; }

        [Display(Name = "Card đồ họa (Chi tiết)")]
        public string? GpuDetail { get; set; }

        [Display(Name = "Màn hình (Chi tiết)")]
        public string? ScreenDetail { get; set; }

        [Display(Name = "Hệ điều hành (Chi tiết)")]
        public string? OperatingSystemDetail { get; set; }

        [Display(Name = "Danh mục")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn một danh mục.")]
        public int CategoryId { get; set; }

        [Display(Name = "Thương hiệu")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn một thương hiệu.")]
        public int BrandId { get; set; }

        [ValidateNever]
        public virtual Category? Category { get; set; }
        [ValidateNever]
        public virtual Brand? Brand { get; set; }
    }
}