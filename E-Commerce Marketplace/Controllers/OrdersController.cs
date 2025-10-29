using E_Commerce_Marketplace.Data;
using E_Commerce_Marketplace.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Marketplace.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 Hiển thị danh sách đơn hàng của shop hiện tại
        public async Task<IActionResult> ManageOrders(string shopId)
        {
            if (string.IsNullOrEmpty(shopId))
                return BadRequest("Thiếu mã cửa hàng.");

            var shopOrders = await _context.ShopOrders
                .Include(s => s.Order)
                    .ThenInclude(o => o.User)
                .Include(s => s.OrderItems)
                    .ThenInclude(i => i.Variant)
                        .ThenInclude(v => v.Product)
                .Where(s => s.ShopId == shopId)
                .OrderByDescending(s => s.Order.OrderDate)
                .ToListAsync();

            return View(shopOrders);
        }

        // 🔹 API cập nhật trạng thái đơn hàng (AJAX)
        [HttpPost]
        public async Task<IActionResult> UpdateStatus([FromForm] string shopOrderId, [FromForm] string status)
        {
            if (string.IsNullOrEmpty(shopOrderId) || string.IsNullOrEmpty(status))
            {
                return Json(new { success = false, message = "Thiếu thông tin cập nhật." });
            }

            var shopOrder = await _context.ShopOrders.FirstOrDefaultAsync(s => s.ShopOrderId == shopOrderId);
            if (shopOrder == null)
            {
                return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
            }

            shopOrder.Status = status;
            _context.ShopOrders.Update(shopOrder);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Đơn hàng đã cập nhật sang trạng thái '{status}'." });
        }
    }
}
