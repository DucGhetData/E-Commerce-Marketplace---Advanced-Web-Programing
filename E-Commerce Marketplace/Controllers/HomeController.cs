using System.Diagnostics;
using E_Commerce_Marketplace.Services;
using Microsoft.AspNetCore.Mvc;
using E_Commerce_Marketplace.Models;

namespace E_Commerce_Marketplace.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _productService;

        public HomeController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var flashSaleProducts = await _productService.GetFlashSaleProductsAsync();
            var recomendedProducts = await _productService.GetAllProductsAsync();
            var model = new HomeViewModel
            {
                FlashSaleProducts = flashSaleProducts,
                RecommendedProducts = recomendedProducts
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

    }
}
