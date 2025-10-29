using E_Commerce_Marketplace.Data;
using E_Commerce_Marketplace.Models.Entities;
using E_Commerce_Marketplace.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace E_Commerce_Marketplace.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
       
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Manage(string shopId)
        {
            if (string.IsNullOrEmpty(shopId))
                return RedirectToAction("Dashboard", "Seller");

            var products = await _context.Products
                .Include(p => p.Variants)
                .Where(p => p.ShopId == shopId)
                .OrderByDescending(p => p.CreateAt)
                .ToListAsync();

            ViewBag.ShopId = shopId;
            return View(products);
        }

        public IActionResult Create(string shopId)
        {
            ViewBag.ShopId = shopId;
            return View();
        }

        [HttpGet]
        public IActionResult AddProduct(string shopId)
        {
            if (string.IsNullOrEmpty(shopId))
                return BadRequest("Thiếu shopId.");

            ViewBag.ShopId = shopId;
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product, IFormFile ProductImage, string VariantsJson)
        {
            try
            {
                // Lấy shopId từ query string hoặc form
                var shopId = Request.Form["shopId"].ToString();

                if (string.IsNullOrEmpty(shopId))
                {
                    return Json(new { success = false, message = "Thiếu mã cửa hàng (shopId)." });
                }
                product.ShopId = shopId;

                // Lưu ảnh nếu có
                if (ProductImage != null && ProductImage.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/products");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProductImage.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ProductImage.CopyToAsync(stream);
                    }

                    product.ProductImage = "/uploads/products/" + fileName;
                }

                product.CreateAt = DateTime.Now;
                
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                //  Lưu các biến thể (variant)
                if (!string.IsNullOrEmpty(VariantsJson))
                {
                    var variants = JsonConvert.DeserializeObject<List<ProductVariant>>(VariantsJson);
                    foreach (var variant in variants)
                    {
                        variant.ProductId = product.ProductId;
                        variant.VariantId = Guid.NewGuid().ToString();
                        _context.ProductVariants.Add(variant);
                    }
                    await _context.SaveChangesAsync();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: /Products/Create
        [HttpPost]
        public async Task<IActionResult> Create(Product model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.CreateAt = DateTime.Now;
            _context.Products.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm sản phẩm thành công!";
            return RedirectToAction("Manage", new { shopId = model.ShopId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Manage");

            var product = await _context.Products
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            ViewBag.Categories = _context.Categories.ToList();
            return View("EditProduct", product);
        }

        // POST: /Products/Edit
        [HttpPost]
        public async Task<IActionResult> EditProduct(
            Product product,
            IFormFile ProductImage,
            string[] VariantIds,
            string[] VariantAttributes,
            decimal[] VariantPrices,
            int[] VariantStocks)
        {
            var existing = await _context.Products
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

            if (existing == null)
                return NotFound();

            // ====== CẬP NHẬT ẢNH ======
            if (ProductImage != null && ProductImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/products");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(ProductImage.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ProductImage.CopyToAsync(stream);
                }
                existing.ProductImage = "/uploads/products/" + fileName;
            }

            // ====== CẬP NHẬT THÔNG TIN CHUNG ======
            existing.ProductName = product.ProductName;
            existing.Description = product.Description;
            existing.CategoryId = product.CategoryId;

            // ====== CẬP NHẬT BIẾN THỂ ======
            // Lấy danh sách biến thể hiện có
            var existingVariants = existing.Variants.ToList();

            // Nếu form trống => xóa tất cả biến thể
            if (VariantAttributes == null || VariantAttributes.Length == 0)
            {
                _context.ProductVariants.RemoveRange(existingVariants);
            }
            else
            {
                // Duyệt từng biến thể trong form
                for (int i = 0; i < VariantAttributes.Length; i++)
                {
                    var variantId = (VariantIds != null && i < VariantIds.Length)
                        ? VariantIds[i]
                        : null;

                    var attr = VariantAttributes[i];
                    var price = (VariantPrices != null && i < VariantPrices.Length) ? VariantPrices[i] : 0;
                    var stock = (VariantStocks != null && i < VariantStocks.Length) ? VariantStocks[i] : 0;

                    if (string.IsNullOrWhiteSpace(attr))
                        continue;

                    var existingVariant = existingVariants.FirstOrDefault(v => v.VariantId == variantId);

                    if (existingVariant != null)
                    {
                        // ✅ Cập nhật biến thể cũ
                        existingVariant.Attributes = attr;
                        existingVariant.Price = price;
                        existingVariant.StockQuantity = stock;
                    }
                    else
                    {
                        // ✅ Thêm biến thể mới (luôn có SKU ngẫu nhiên để tránh lỗi null)
                        existing.Variants.Add(new ProductVariant
                        {
                            VariantId = Guid.NewGuid().ToString(),
                            ProductId = existing.ProductId,
                            Sku = $"{product.ProductName.ToUpper().Replace(" ", "")}-{Guid.NewGuid().ToString("N")[..6]}",
                            Attributes = attr,
                            Price = price,
                            StockQuantity = stock
                        });
                    }
                }

                // ✅ Xóa các biến thể không còn trong form
                var formVariantIds = VariantIds?.Where(id => !string.IsNullOrEmpty(id)).ToList() ?? new List<string>();
                var toRemove = existingVariants.Where(v => !formVariantIds.Contains(v.VariantId)).ToList();
                if (toRemove.Any())
                {
                    _context.ProductVariants.RemoveRange(toRemove);
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Manage", new { shopId = existing.ShopId });
        }



        // POST: /Products/Delete/{id}
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return Json(new { success = false, message = "Thiếu ID sản phẩm." });

            var product = await _context.Products
            .Include(p => p.Variants)
            .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return Json(new { success = false, message = "Không tìm thấy sản phẩm." });

            try
            {
                // Xóa các biến thể liên quan trước
                if (product.Variants != null && product.Variants.Any())
                {
                    _context.ProductVariants.RemoveRange(product.Variants);
                }

                // Xóa file ảnh nếu có
                if (!string.IsNullOrEmpty(product.ProductImage))
                {
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ProductImage.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                        System.IO.File.Delete(imagePath);
                }

                // Xóa sản phẩm
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });

            }

        }




    }
}
