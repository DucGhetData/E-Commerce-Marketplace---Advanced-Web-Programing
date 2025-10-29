using E_Commerce_Marketplace.Models.Entities;
using E_Commerce_Marketplace.Repositories;

namespace E_Commerce_Marketplace.Services
{
    public class ShopService: IShopService
    {
        private readonly IUnitOfWork _unitOfWork;


        public ShopService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateShopAsync(Shop shop)
        {
            await _unitOfWork.Shops.AddAsync(shop); 
            await _unitOfWork.SaveChangesAsync();    
        }

        public async Task<Shop?> GetByOwnerIdAsync(string ownerId)
        {
            // Lấy danh sách shop theo OwnerId từ repository
            var shops = await _unitOfWork.Shops.GetAllAsync();
            return shops.FirstOrDefault(s => s.OwnerId == ownerId);
        }
    }
}
