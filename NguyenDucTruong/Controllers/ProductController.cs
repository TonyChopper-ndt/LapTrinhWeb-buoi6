using Microsoft.AspNetCore.Mvc;
using NguyenDucTruong.Models;
using NguyenDucTruong.Repositories;

namespace NguyenDucTruong.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var products = categoryId.HasValue
                ? await _productRepository.GetByCategoryAsync(categoryId.Value)
                : await _productRepository.GetAllAsync();

            var model = new ProductIndexViewModel
            {
                Products = products,
                Categories = await _categoryRepository.GetAllAsync(),
                CategoryId = categoryId
            };

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
