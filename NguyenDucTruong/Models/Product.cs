using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenDucTruong.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ten san pham la bat buoc")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100000000, ErrorMessage = "Gia san pham khong hop le")]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        [Display(Name = "Danh muc")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public List<ProductImage> Images { get; set; } = new List<ProductImage>();
    }
}
