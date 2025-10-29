using E_Commerce_Marketplace.Models;
using E_Commerce_Marketplace.Services;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Marketplace.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        // GET: /Auth/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.RegisterAsync(model);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction(nameof(Login));
            }

            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        // GET: /Auth/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.LoginAsync(model);

            if (result.Success)
            {
                // Lưu thông tin user vào session
                var userData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(
                    System.Text.Json.JsonSerializer.Serialize(result.Data));

                HttpContext.Session.SetString("UserId", userData["UserId"]);
                HttpContext.Session.SetString("Username", userData["Username"]);
                HttpContext.Session.SetString("Email", userData["Email"]);

                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        // GET: /Auth/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Đăng xuất thành công";
            return RedirectToAction("Index", "Home");
        }

        // API để kiểm tra email availability (cho AJAX validation)
        [HttpGet]
        public async Task<IActionResult> CheckEmailAvailability(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Json(new { available = false });
            }

            var available = await _authService.IsEmailAvailableAsync(email);
            return Json(new { available });
        }

        // API để kiểm tra phone availability (cho AJAX validation)
        [HttpGet]
        public async Task<IActionResult> CheckPhoneAvailability(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return Json(new { available = false });
            }

            var available = await _authService.IsPhoneNumberAvailableAsync(phoneNumber);
            return Json(new { available });
        }

      
    }
}