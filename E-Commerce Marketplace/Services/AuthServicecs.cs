using BCrypt.Net;
using E_Commerce_Marketplace.Models;
using E_Commerce_Marketplace.Models.Entities;
using E_Commerce_Marketplace.Repositories;
using static E_Commerce_Marketplace.Services.IAuthService;

namespace E_Commerce_Marketplace.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUnitOfWork unitOfWork, ILogger<AuthService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ServiceResult> RegisterAsync(RegisterViewModel model)
        {
            try
            {
                // Kiểm tra email đã tồn tại
                if (await _unitOfWork.Users.IsEmailExistsAsync(model.Email))
                {
                    return ServiceResult.FailureResult("Email đã được sử dụng");
                }

                // Kiểm tra số điện thoại đã tồn tại
                if (await _unitOfWork.Users.IsPhoneNumberExistsAsync(model.PhoneNumber))
                {
                    return ServiceResult.FailureResult("Số điện thoại đã được sử dụng");
                }

                // Tạo username từ email (phần trước @)
                string username = model.Email.Split('@')[0];

                // Kiểm tra username đã tồn tại, nếu có thì thêm số ngẫu nhiên
                if (await _unitOfWork.Users.IsUsernameExistsAsync(username))
                {
                    username = $"{username}{new Random().Next(1000, 9999)}";
                }

                // Hash password
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);

                // Tạo user mới
                var user = new User
                {
                    UserId = Guid.NewGuid().ToString(),
                    Username = username,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Password = hashedPassword
                };

                // Thêm user vào database
                await _unitOfWork.Users.AddAsync(user);

                // Lưu thay đổi
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation($"User registered successfully: {user.Email}");

                return ServiceResult.SuccessResult("Đăng ký thành công", new { UserId = user.UserId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration");
                return ServiceResult.FailureResult("Đã xảy ra lỗi trong quá trình đăng ký. Vui lòng thử lại sau.");
            }
        }

        public async Task<ServiceResult> LoginAsync(LoginViewModel model)
        {
            try
            {
                // Tìm user theo email hoặc username
                var user = await _unitOfWork.Users.GetByEmailAsync(model.EmailOrUsername);

                if (user == null)
                {
                    user = await _unitOfWork.Users.GetByUsernameAsync(model.EmailOrUsername);
                }

                if (user == null)
                {
                    return ServiceResult.FailureResult("Email hoặc mật khẩu không đúng");
                }

                // Kiểm tra password
                if (!BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                {
                    return ServiceResult.FailureResult("Email hoặc mật khẩu không đúng");
                }

                _logger.LogInformation($"User logged in successfully: {user.Email}");

                return ServiceResult.SuccessResult("Đăng nhập thành công", new
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user login");
                return ServiceResult.FailureResult("Đã xảy ra lỗi trong quá trình đăng nhập. Vui lòng thử lại sau.");
            }
        }

        public async Task<bool> IsEmailAvailableAsync(string email)
        {
            return !await _unitOfWork.Users.IsEmailExistsAsync(email);
        }

        public async Task<bool> IsUsernameAvailableAsync(string username)
        {
            return !await _unitOfWork.Users.IsUsernameExistsAsync(username);
        }

        public async Task<bool> IsPhoneNumberAvailableAsync(string phoneNumber)
        {
            return !await _unitOfWork.Users.IsPhoneNumberExistsAsync(phoneNumber);
        }
    }
}