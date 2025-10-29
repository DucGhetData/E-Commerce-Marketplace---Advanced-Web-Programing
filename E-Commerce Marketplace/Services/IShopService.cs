using E_Commerce_Marketplace.Models.Entities;

namespace E_Commerce_Marketplace.Services
{
    public interface IShopService
    {
        Task<Shop?> GetByOwnerIdAsync(string ownerId);
        Task CreateShopAsync(Shop shop);
    }
}
