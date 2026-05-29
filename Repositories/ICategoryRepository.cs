using _2380600634_HoDacHiep_BTVNBUOI6.Models;

namespace _2380600634_HoDacHiep_BTVNBUOI6.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
    }
}