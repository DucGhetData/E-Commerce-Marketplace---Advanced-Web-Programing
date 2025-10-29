using E_Commerce_Marketplace.Data;
using E_Commerce_Marketplace.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Marketplace.Repositories
{
    public class ShopRepository: IShopRepository
    {
        private readonly ApplicationDbContext _context;
        public ShopRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Shop shop)
        {
            await _context.Shops.AddAsync(shop);
        }

        public async Task<Shop> GetByIdAsync(string id)
        {
            return await _context.Shops.FirstOrDefaultAsync(s => s.ShopId == id);
        }
        public async Task<IEnumerable<Shop>> GetAllAsync()
        {
            return await _context.Shops.ToListAsync();
        }
    }
}
