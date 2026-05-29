using _2380600634_HoDacHiep_BTVNBUOI6.Models;
using Microsoft.EntityFrameworkCore;

namespace _2380600634_HoDacHiep_BTVNBUOI6.Repositories
{
    public class EFCategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public EFCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }
    }
}