using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using _2380600634_HoDacHiep_BTVNBUOI6.Repositories;

namespace _2380600634_HoDacHiep_BTVNBUOI6.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;

        // Tiêm ICategoryRepository vào Controller
        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // Dùng async Task vì EF Core truy xuất Database cần thời gian chờ
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllCategoriesAsync();
            return View(categories);
        }
    }
}