using Albiflora.API.Data;
using Albiflora.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Albiflora.API.Entities
{
    public static class AppInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Применяем миграции
            await context.Database.MigrateAsync();

            // Проверяем, нужно ли вообще что-то делать
            if (await context.Users.AnyAsync(u => u.Role == "admin") && await context.Shops.AnyAsync())
                return;

            // Используем транзакцию для атомарности
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                // 1. Создаем админа, если его нет
                var admin = await context.Users.FirstOrDefaultAsync(u => u.Role == "admin");
                if (admin == null)
                {
                    admin = new User
                    {
                        Email = "director@albiflora.ru",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("AdminPassword2026!"),
                        Role = "admin",
                        TariffPlan = 2,
                        IsSubscriptionActive = true,
                        SubscriptionEndDate = DateTime.UtcNow.AddYears(1)
                    };
                    context.Users.Add(admin);
                    await context.SaveChangesAsync();
                }

                // 2. Создаем "Главный магазин", если нет ни одного
                if (!await context.Shops.AnyAsync())
                {
                    var shop = new Shop
                    {
                        Name = "Albiflora Главный Филиал",
                        Address = "г. Ростов-на-Дону, ул. Большая Садовая, д. 45",
                        LicenseKey = "MAIN-ROSTOV-2026",
                        OwnerId = admin.Id,
                        CreatedAt = DateTime.UtcNow,
                        IsSubscriptionActive = true
                    };
                    context.Shops.Add(shop);
                    await context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}