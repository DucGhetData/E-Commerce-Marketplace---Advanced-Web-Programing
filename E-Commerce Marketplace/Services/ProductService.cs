using E_Commerce_Marketplace.Models.Entities;
using E_Commerce_Marketplace.Repositories;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Marketplace.Services
{
    public class ProductService: IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetFlashSaleProductsAsync()
        {
            return await _productRepository.GetFlashSaleProductsAsync();
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllProductsAsync();
        }

        public async Task<Product?> GetProductByIdAsync(string productId)
        {
            return await _productRepository.GetProductByIdAsync(productId);

        }

        
    }
}
