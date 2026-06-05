using System.ComponentModel.DataAnnotations;

namespace NguyenDucTruong.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ten danh muc la bat buoc")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public List<Product> Products { get; set; } = new List<Product>();
    }
}
