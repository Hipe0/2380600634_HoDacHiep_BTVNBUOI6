using _2380600634_HoDacHiep_BTVNBUOI6.Models;

namespace _2380600634_HoDacHiep_BTVNBUOI6.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}