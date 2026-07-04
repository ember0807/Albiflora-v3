using Albiflora.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Albiflora.API.Controllers
{
    [Authorize(Roles = "Admin,Florist")]
    [ApiController]
    [Route("api/[controller]")]
    public class SmartInventoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SmartInventoryController(ApplicationDbContext context) => _context = context;

        private int GetUserShopId() => int.Parse(User.FindFirst("shopId")?.Value ?? "0");

        [HttpGet("predictive-plan")]
        public async Task<IActionResult> GetPredictivePlan()
        {
            var shopId = GetUserShopId();
            var now = DateTime.UtcNow;

            // 1. Учет праздников (Пункт 1)
            double holidayMultiplier = CheckHolidayMultiplier(now);

            // Получаем остатки и продажи
            var inventory = await _context.Inventory.Include(i => i.Flower).Where(i => i.ShopId == shopId).ToListAsync();
            var recentSales = await _context.Sales.Where(s => s.ShopId == shopId && s.SaleDate >= now.AddDays(-14)).ToListAsync();

            // 2. Логистика (Пункт 4: Анализ избытка для других магазинов)
            var surplusItems = inventory.Where(i => i.Quantity > 20 && (i.ExpiryDate - now).Days < 3).ToList();

            // 3. Расчет для каждой позиции
            var plan = inventory.GroupBy(i => i.Flower.Name).Select(g => {
                var avgDailySales = recentSales.Where(s => s.ItemName == g.Key).Sum(s => s.Quantity) / 14.0;
                var currentStock = g.Sum(x => x.Quantity);

                // Прогноз с учетом праздников
                int needed = (int)Math.Ceiling(avgDailySales * 7 * holidayMultiplier);
                int orderQty = Math.Max(0, needed - currentStock);

                return new
                {
                    Flower = g.Key,
                    RecommendedOrder = orderQty,
                    // Динамическая цена (Пункт 2)
                    SuggestedDiscount = (g.Any(x => (x.ExpiryDate - now).Days < 2)) ? 40 : 0,
                    LogisticsAdvice = (currentStock > 30) ? "Переместить 15 шт в филиал №2" : "Оставить на точке"
                };
            });

            return Ok(new
            {
                ForecastDate = now,
                HolidayMode = holidayMultiplier > 1.0,
                Plan = plan
            });
        }

        // Вспомогательный метод (Пункт 1)
        private double CheckHolidayMultiplier(DateTime date)
        {
            // Здесь должна быть логика проверки даты (например, за 5 дней до 8 марта)
            if (date.Month == 3 && date.Day <= 8) return 3.0; // 8 марта
            if (date.Month == 2 && date.Day >= 10 && date.Day <= 14) return 2.5; // 14 февраля
            return 1.0;
        }
    }
}