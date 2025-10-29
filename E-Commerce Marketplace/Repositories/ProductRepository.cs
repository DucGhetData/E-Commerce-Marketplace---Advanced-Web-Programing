using E_Commerce_Marketplace.Data;
using E_Commerce_Marketplace.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Marketplace.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetFlashSaleProductsAsync();

        Task<IEnumerable<Product>> GetAllProductsAsync();

        Task<Product?> GetProductByIdAsync(string productId);

    }
    public class ProductRepository: GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Product>> GetFlashSaleProductsAsync()
        {
            // Ví dụ: Lấy 8 sản phẩm mới nhất hoặc flash sale
            return await _dbSet
                .OrderByDescending(p => p.CreateAt)
                .Take(8)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _dbSet
                .Include(p => p.Variants)
                .Include(p => p.Shop)
                .OrderByDescending(p => p.CreateAt)
                .Take(20)
                .ToListAsync();
               
        }

        public async Task<Product?> GetProductByIdAsync(string productId)
        {
            return await _dbSet
                .Include(p => p.Variants)
                .Include(p => p.Shop)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }


    }
}
