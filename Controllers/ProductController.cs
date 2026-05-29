using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using _2380600634_HoDacHiep_BTVNBUOI6.Repositories;

namespace _2380600634_HoDacHiep_BTVNBUOI6.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
        }
    }
}