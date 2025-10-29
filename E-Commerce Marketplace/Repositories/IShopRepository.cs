using E_Commerce_Marketplace.Models.Entities;

namespace E_Commerce_Marketplace.Repositories
{
    public interface IShopRepository
    {
        Task AddAsync(Shop shop);
        Task<Shop> GetByIdAsync(string id);
        Task<IEnumerable<Shop>> GetAllAsync();
    }
}
