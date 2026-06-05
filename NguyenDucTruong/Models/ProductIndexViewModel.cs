namespace NguyenDucTruong.Models
{
    public class ProductIndexViewModel
    {
        public IEnumerable<Product> Products { get; set; } = new List<Product>();

        public IEnumerable<Category> Categories { get; set; } = new List<Category>();

        public int? CategoryId { get; set; }
    }
}
