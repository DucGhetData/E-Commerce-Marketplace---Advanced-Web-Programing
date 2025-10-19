using E_Commerce_Marketplace.Models.Entities;

namespace E_Commerce_Marketplace.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByPhoneNumberAsync(string phoneNumber);
        Task<bool> IsEmailExistsAsync(string email);
        Task<bool> IsUsernameExistsAsync(string username);
        Task<bool> IsPhoneNumberExistsAsync(string phoneNumber);
    }
}