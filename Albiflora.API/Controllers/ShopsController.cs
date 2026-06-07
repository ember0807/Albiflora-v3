using Albiflora.API.Data;
using Albiflora.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Albiflora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShopsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Shops
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Shop>>> GetShops()
        {
            return await _context.Shops.ToListAsync();
        }

        // GET: api/Shops/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Shop>> GetShop(int id)
        {
            var shop = await _context.Shops.FindAsync(id);
            if (shop == null) return NotFound(new { message = "Магазин не найден" });
            return Ok(shop);
        }

        // POST: api/Shops
        [HttpPost]
        public async Task<ActionResult<Shop>> CreateShop(Shop shop)
        {
            if (string.IsNullOrEmpty(shop.LicenseKey))
            {
                shop.LicenseKey = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            }

            shop.CreatedAt = DateTime.UtcNow;
            shop.IsSubscriptionActive = true;
            shop.SubscriptionEndDate = DateTime.UtcNow.AddDays(14); // Пробный период

            _context.Shops.Add(shop);
            await _context.SaveChangesAsync();

            return Ok(shop);
        }

        // POST: api/Shops/{id}/toggle-ai
        // Метод для включения/выключения ИИ в конкретном магазине с проверкой тарифа владельца
        [HttpPost("{id}/toggle-ai")]
        public async Task<IActionResult> ToggleAi(int id, [FromBody] bool enable)
        {
            // Загружаем магазин вместе с владельцем (User)
            var shop = await _context.Shops
                .Include(s => s.Owner)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shop == null) return NotFound(new { message = "Магазин не найден" });

            var owner = shop.Owner;
            if (owner == null) return BadRequest(new { message = "У магазина не назначен владелец" });

            // Если хотим включить ИИ, проверяем лимиты
            if (enable)
            {
                // Считаем, сколько магазинов у этого директора уже имеют включенный ИИ
                var activeAiShopsCount = await _context.Shops
                    .CountAsync(s => s.OwnerId == owner.Id && s.IsAiEnabled);

                // Логика тарифов:
                // 0 (Free) = 0 магазинов
                // 1 (Pro) = 1 магазин
                // 2 (Business) = 3 магазина
                int limit = owner.TariffPlan switch
                {
                    1 => 1,
                    2 => 3,
                    _ => 0
                };

                if (activeAiShopsCount >= limit)
                {
                    return BadRequest(new
                    {
                        message = $"Лимит достигнут. Ваш тариф позволяет использовать ИИ только для {limit} магазинов."
                    });
                }
            }

            // Применяем настройки
            shop.IsAiEnabled = enable;
            await _context.SaveChangesAsync();

            return Ok(new { isAiEnabled = shop.IsAiEnabled });
        }

        // GET: api/Shops/verify/{key}
        [HttpGet("verify/{key}")]
        public async Task<ActionResult<Shop>> VerifyLicense(string key)
        {
            var shop = await _context.Shops
                .FirstOrDefaultAsync(s => s.LicenseKey == key);

            if (shop == null) return NotFound("Неверный лицензионный ключ");

            return Ok(shop);
        }
    }
}