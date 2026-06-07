using Albiflora.API.Data;
using Albiflora.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Albiflora.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AiForecastController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AiForecastController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("stock-analysis/{shopId}")]
        public async Task<IActionResult> GetStockAnalysis(int shopId)
        {
            var now = DateTime.UtcNow;
            var historyWindow = now.AddDays(-14); // Окно анализа продаж — 2 недели

            // 1. Извлекаем текущие остатки на складе магазина (где цветы ещё не закончились)
            var inventoryItems = await _context.Inventory
                .Include(i => i.Flower)
                .Where(i => i.ShopId == shopId && i.Quantity > 0)
                .ToListAsync();

            // 2. Извлекаем историю продаж этого магазина за 2 недели
            var sales = await _context.Sales
                .Where(s => s.ShopId == shopId && s.SaleDate >= historyWindow)
                .ToListAsync();

            // Если склад пуст, возвращаем дефолтные безопасные данные
            if (!inventoryItems.Any())
            {
                return Ok(new
                {
                    GeneratedAt = now,
                    CriticalItems = Array.Empty<object>(),
                    ProcurementSuggestions = Array.Empty<object>(),
                    StockHealthIndex = 100
                });
            }

            // --- ПОДСЧЁТ 1: РИСК УВЯДАНИЯ И АВТО-СКИДКИ ---
            var criticalItems = inventoryItems
                .Select(i => {
                    // Разница в днях между датой истечения и сегодняшним днём
                    int daysToWilt = (i.ExpiryDate - now).Days;

                    // Формируем понятное флористу имя товара
                    string flowerName = i.Flower != null
                        ? (!string.IsNullOrEmpty(i.Flower.Variety) ? $"{i.Flower.Name} ({i.Flower.Variety})" : i.Flower.Name)
                        : "Цветок без названия";

                    // Вычисляем динамическую вероятность списания и скидку, если они не заданы в БД
                    decimal wasteProb = i.WasteProbability > 0 ? i.WasteProbability : (daysToWilt <= 1 ? 0.95m : (daysToWilt <= 3 ? 0.50m : 0.10m));
                    decimal recDiscount = i.RecommendedDiscount > 0 ? i.RecommendedDiscount : (daysToWilt <= 1 ? 50m : (daysToWilt <= 3 ? 20m : 0m));

                    return new
                    {
                        FlowerName = flowerName,
                        StemsLeft = i.Quantity,
                        DaysToWilt = daysToWilt,
                        WasteProbability = Math.Round(wasteProb * 100, 0), // Переводим в проценты для фронта
                        RecommendedDiscount = recDiscount,
                        Action = daysToWilt <= 1
                            ? $"Критический риск списания ({Math.Round(wasteProb * 100)}%)! Срочно установить скидку {recDiscount}% или пустить в букет дня."
                            : $"Умеренный риск. Скидка {recDiscount}%. Рекомендуется использовать в сборных матричных композициях."
                    };
                })
                .Where(x => x.DaysToWilt <= 3) // Нас интересуют только те, кому осталось жить 3 дня и меньше
                .OrderBy(x => x.DaysToWilt)
                .ToList();

            // --- ПОДСЧЁТ 2: ИНДЕКС ЗДОРОВЬЯ СКЛАДА ---
            int totalStems = inventoryItems.Sum(i => i.Quantity);
            // Считаем свежими те цветы, у которых прошло меньше половины их общего срока годности
            int freshStems = inventoryItems
                .Where(i => {
                    int shelfLife = i.Flower?.ShelfLifeDays > 0 ? i.Flower.ShelfLifeDays : 10;
                    return (i.ExpiryDate - now).Days > (shelfLife / 2);
                })
                .Sum(i => i.Quantity);

            int stockHealthIndex = totalStems > 0 ? (int)((double)freshStems / totalStems * 100) : 100;

            // --- ПОДСЧЁТ 3: УМНАЯ ЗАКУПКА (АНАЛИЗ СКОРОСТИ ПРОДАЖ) ---
            // Группируем продажи по ItemName и высчитываем среднее количество проданных штук в день
            var salesVelocity = sales
                .GroupBy(s => s.ItemName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity) / 14.0, StringComparer.OrdinalIgnoreCase);

            // Группируем текущие остатки по имени цветка, чтобы знать суммарный запас на текущий момент
            var currentStockGrouped = inventoryItems
                .Where(i => i.Flower != null)
                .GroupBy(i => i.Flower.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity), StringComparer.OrdinalIgnoreCase);

            // Объединяем все уникальные имена цветов из склада и продаж, чтобы ИИ ничего не упустил
            var allFlowerNames = inventoryItems
                .Where(i => i.Flower != null)
                .Select(i => i.Flower.Name)
                .Concat(sales.Select(s => s.ItemName))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var procurementSuggestions = allFlowerNames
                .Select(name => {
                    salesVelocity.TryGetValue(name, out double dailyRate);
                    currentStockGrouped.TryGetValue(name, out int currentStock);

                    // ИИ планирует закупку на 7 дней вперед на основе темпа продаж
                    int targetStockForWeek = (int)Math.Ceiling(dailyRate * 7);

                    // Если продаж не было, но позиция базовая — ставим минимальный страховой запас (например, 15 шт)
                    if (targetStockForWeek == 0) targetStockForWeek = 15;

                    int recommendedQuantity = targetStockForWeek - currentStock;

                    return new
                    {
                        FlowerName = name,
                        CurrentStock = currentStock,
                        RecommendedQuantity = recommendedQuantity > 0 ? recommendedQuantity : 0,
                        Priority = recommendedQuantity > 40 ? "Критический" : (recommendedQuantity > 15 ? "Средний" : "Низкий"),
                        Reason = dailyRate > 0
                            ? $"Темп продаж: {Math.Round(dailyRate, 1)} шт/день. Необходимый недельный лимит: {targetStockForWeek} шт."
                            : "Формирование базового витринного ассортимента точки."
                    };
                })
                .Where(x => x.RecommendedQuantity > 0) // Показываем только дефицитные позиции
                .OrderByDescending(x => x.RecommendedQuantity)
                .ToList();

            // Финальный выхлоп для фронтенда
            return Ok(new
            {
                GeneratedAt = now,
                CriticalItems = criticalItems,
                ProcurementSuggestions = procurementSuggestions,
                StockHealthIndex = Math.Clamp(stockHealthIndex, 0, 100)
            });
        }
    }
}