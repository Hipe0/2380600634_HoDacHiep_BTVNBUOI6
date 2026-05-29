using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380600634_HoDacHiep_BTVNBUOI6.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc"), StringLength(100, ErrorMessage = "Tên sản phẩm không vượt quá 100 ký tự")]
        public string Name { get; set; }

        [Range(0.01, 10000.00, ErrorMessage = "Giá sản phẩm phải nằm trong khoảng từ 0.01 đến 10000.00")]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public string? ImageUrl { get; set; } // Ảnh chính

        // Khóa ngoại liên kết với bảng Category
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        // Mối quan hệ 1-N: Một sản phẩm có nhiều ảnh phụ
        public List<ProductImage>? Images { get; set; }
    }
}