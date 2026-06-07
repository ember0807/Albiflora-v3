using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Albiflora.API.Data;
using Albiflora.API.Entities;
using Albiflora.API.DTOs;

namespace Albiflora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BouquetsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public BouquetsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 1. GET: Получение всех букетов из БД
        [HttpGet]
        public async Task<IActionResult> GetBouquets()
        {
            var bouquets = await _context.Bouquets.ToListAsync();
            return Ok(bouquets);
        }

        // 2. POST: Создание букета + списание остатков (Транзакция)
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateBouquet(
    [FromForm] string name,
    [FromForm] decimal price,
    [FromForm] int shopId,
    [FromForm] string ingredientsJson,
    IFormFile photo)
        {
            if (photo == null) return BadRequest("Фото обязательно");

            // 1. Сохранение фото 
            string uploadsFolder = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(photo.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create)) { await photo.CopyToAsync(fileStream); }
            string fileUrl = $"/uploads/{uniqueFileName}";

            // 2. Десериализация
            var ingredients = JsonSerializer.Deserialize<List<IngredientDto>>(ingredientsJson);

            // 3. Создаем букет
            var bouquet = new Bouquet
            {
                ShopId = shopId,
                Name = name,
                Price = price,
                PhotoUrl = fileUrl,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bouquets.Add(bouquet);
            await _context.SaveChangesAsync();

            // 4. Просто сохраняем состав букета для истории
            foreach (var ing in ingredients)
            {
                // ПРОВЕРКА: Существует ли такой товар на складе?
                var exists = await _context.Inventory.AnyAsync(i => i.Id == ing.InventoryItemId);

                if (exists)
                {
                    _context.BouquetItems.Add(new BouquetItem
                    {
                        BouquetId = bouquet.Id,
                        InventoryItemId = ing.InventoryItemId,
                        Quantity = ing.Quantity
                    });
                }
                else
                {
                    // Если ID не найден, просто пропускаем его или логируем ошибку
                    Console.WriteLine($"Товар с ID {ing.InventoryItemId} не найден, пропуск.");
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }
        //удаление букета
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBouquet(int id)
        {
            var bouquet = await _context.Bouquets.FindAsync(id);
            if (bouquet == null) return NotFound();

            _context.Bouquets.Remove(bouquet);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

}