using Albiflora.API.Data;
using Albiflora.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Albiflora.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("create-checkout")]
        public async Task<IActionResult> CreateCheckout([FromBody] CheckoutRequest request)
        {
            // 1. Ищем магазин в бд
            var shop = await _context.Shops.FirstOrDefaultAsync(s => s.Id == request.ShopId);
            if (shop == null)
            {
                return NotFound(new { message = "Магазин не найден" });
            }

            // 2. Ищем пользователя (директора) по переданному ID
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId);
            if (user == null)
            {
                return NotFound(new { message = "Пользователь не найден" });
            }

            // АКТИВАЦИЯ ДЛЯ МАГАЗИНА 
            shop.TariffPlan = request.TariffPlan;
            shop.IsSubscriptionActive = true;
            shop.SubscriptionEndDate = DateTime.UtcNow.AddMonths(1);

            // АКТИВАЦИЯ ДЛЯ ПОЛЬЗОВАТЕЛЯ (ДИРЕКТОРА)
            user.TariffPlan = request.TariffPlan;
            user.IsSubscriptionActive = true;
            user.SubscriptionEndDate = DateTime.UtcNow.AddMonths(1);

            // Сохраняем изменения обоим объектам
            await _context.SaveChangesAsync();

            return Ok(new { success = true, tariffPlan = request.TariffPlan });
        }

        public class CheckoutRequest
        {
            public int ShopId { get; set; }
            public int UserId { get; set; }
            public int TariffPlan { get; set; }
            public decimal Amount { get; set; }
        }
    }
}