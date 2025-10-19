using E_Commerce_Marketplace.Models;

namespace E_Commerce_Marketplace.Services
{
    public interface IAuthService
    {
        Task<ServiceResult> RegisterAsync(RegisterViewModel model);
        Task<ServiceResult> LoginAsync(LoginViewModel model);
        Task<bool> IsEmailAvailableAsync(string email);
        Task<bool> IsUsernameAvailableAsync(string username);
        Task<bool> IsPhoneNumberAvailableAsync(string phoneNumber);
    }

    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public static ServiceResult SuccessResult(string message = "Thành công", object data = null)
        {
            return new ServiceResult
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ServiceResult FailureResult(string message)
        {
            return new ServiceResult
            {
                Success = false,
                Message = message
            };
        }
    }
}