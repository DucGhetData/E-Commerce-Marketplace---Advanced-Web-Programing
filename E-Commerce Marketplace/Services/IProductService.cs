using E_Commerce_Marketplace.Models.Entities;

namespace E_Commerce_Marketplace.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetFlashSaleProductsAsync();

        Task<IEnumerable<Product>> GetAllProductsAsync();

        Task<Product?> GetProductByIdAsync(string productId);
    }
}
