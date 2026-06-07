using Albiflora.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Albiflora.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка точности для всех денежных полей
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var properties = entityType.GetProperties()
                    .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

                foreach (var property in properties)
                {
                    property.SetPrecision(18);
                    property.SetScale(2);
                }
            }

            // Добавляем уникальный индекс для ключа лицензии
            modelBuilder.Entity<Shop>().HasIndex(s => s.LicenseKey).IsUnique();

            // --- НАСТРОЙКА СВЯЗЕЙ ---

            // 1. Связь: Магазин принадлежит Владельцу (Director)
            modelBuilder.Entity<Shop>()
                .HasOne(s => s.Owner)
                .WithMany(u => u.OwnedShops)
                .HasForeignKey(s => s.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Связь: Пользователь (Флорист) работает в Магазине
            modelBuilder.Entity<User>()
                .HasOne(u => u.Shop)
                .WithMany() // У магазина нет коллекции сотрудников в модели User
                .HasForeignKey(u => u.ShopId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- СИДИНГ ДАННЫХ ---
            DbSeeder.SeedData(modelBuilder);
        }

        public DbSet<Sale> Sales { get; set; }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<Flower> Flowers { get; set; }
        public DbSet<InventoryItem> Inventory { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Bouquet> Bouquets { get; set; }
        public DbSet<BouquetItem> BouquetItems { get; set; }
    }
}