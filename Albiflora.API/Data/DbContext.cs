using Albiflora.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Albiflora.API.Data;

public class ApplicationDbContext : DbContext
{
    private readonly IHttpContextAccessor _http;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IHttpContextAccessor http) : base(options)
    {
        _http = http;
    }

    private int? CurrentShopId =>
        int.TryParse(_http.HttpContext?.User?.FindFirst("shopId")?.Value, out var id)
            ? id
            : null;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // GLOBAL TENANT FILTER
        // =========================

        modelBuilder.Entity<Flower>()
            .HasQueryFilter(x => !CurrentShopId.HasValue || x.ShopId == CurrentShopId);

        modelBuilder.Entity<InventoryItem>()
            .HasQueryFilter(x => !CurrentShopId.HasValue || x.ShopId == CurrentShopId);

        modelBuilder.Entity<Sale>()
            .HasQueryFilter(x => !CurrentShopId.HasValue || x.ShopId == CurrentShopId);

        modelBuilder.Entity<Transaction>()
            .HasQueryFilter(x => !CurrentShopId.HasValue || x.ShopId == CurrentShopId);

        modelBuilder.Entity<Bouquet>()
            .HasQueryFilter(x => !CurrentShopId.HasValue || x.ShopId == CurrentShopId);

        // =========================
        // INDEXES (REAL HOT PATHS)
        // =========================

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Shop>()
            .HasIndex(x => x.LicenseKey)
            .IsUnique();

        modelBuilder.Entity<InventoryItem>()
            .HasIndex(x => new { x.ShopId, x.FlowerId });

        modelBuilder.Entity<Sale>()
            .HasIndex(x => new { x.ShopId, x.SaleDate });

        modelBuilder.Entity<Transaction>()
            .HasIndex(x => new { x.ShopId, x.Date });

        // =========================
        // RELATIONSHIPS
        // =========================

        modelBuilder.Entity<Shop>()
            .HasOne(s => s.Owner)
            .WithMany(u => u.OwnedShops)
            .HasForeignKey(s => s.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasOne(u => u.Shop)
            .WithMany()
            .HasForeignKey(u => u.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // CONCURRENCY SAFETY
        // =========================

        modelBuilder.Entity<InventoryItem>()
            .Property(x => x.RowVersion)
            .IsRowVersion();
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Shop> Shops => Set<Shop>();
    public DbSet<Flower> Flowers => Set<Flower>();
    public DbSet<InventoryItem> Inventory => Set<InventoryItem>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Bouquet> Bouquets => Set<Bouquet>();
    public DbSet<BouquetItem> BouquetItems => Set<BouquetItem>();
}