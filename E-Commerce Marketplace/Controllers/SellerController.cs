using E_Commerce_Marketplace.Models.Entities;
using E_Commerce_Marketplace.Services;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Marketplace.Controllers
{
    public class SellerController : Controller
    {
        private readonly IShopService _shopService;

        public SellerController(IShopService shopService)
        {
            _shopService = shopService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Auth");

            var shop = await _shopService.GetByOwnerIdAsync(userId);
            if (shop != null)
                return RedirectToAction("Dashboard", new { id = shop.ShopId });

            return RedirectToAction("Register");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Shop model)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Auth");

            model.OwnerId = userId;
            model.CreateAt = DateTime.Now;

            await _shopService.CreateShopAsync(model);

            TempData["Success"] = "Đăng ký gian hàng thành công!";
            return RedirectToAction("Dashboard", new { id = model.ShopId });
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Auth");

            var shop = await _shopService.GetByOwnerIdAsync(userId);
            ViewBag.ShopId = shop?.ShopId;

            return View();
        }

    }
}
