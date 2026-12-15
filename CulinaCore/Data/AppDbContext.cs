using CulinaCore.Models;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<RecipeLine> RecipeLines => Set<RecipeLine>();
    public DbSet<StockBatch> StockBatches => Set<StockBatch>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleLine> SaleLines => Set<SaleLine>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseLine> PurchaseLines => Set<PurchaseLine>();
    public DbSet<WasteRecord> WasteRecords => Set<WasteRecord>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();
        b.Entity<Ingredient>().HasIndex(x => x.Sku).IsUnique();
        b.Entity<MenuItem>().HasIndex(x => x.Sku).IsUnique();
        b.Entity<RecipeLine>().HasIndex(x => new { x.MenuItemId, x.IngredientId }).IsUnique();
        foreach (var type in new[] { typeof(Ingredient), typeof(MenuItem), typeof(RecipeLine), typeof(StockBatch), typeof(StockMovement), typeof(Sale), typeof(SaleLine), typeof(PurchaseOrder), typeof(PurchaseLine), typeof(WasteRecord) })
        {
            // Financial and quantity values use fixed precision in MySQL.
        }
        b.Entity<Ingredient>().Property(x => x.UnitCost).HasPrecision(10, 2);
        b.Entity<Ingredient>().Property(x => x.ParLevel).HasPrecision(10, 3);
        b.Entity<StockBatch>().Property(x => x.Quantity).HasPrecision(12, 3);
        b.Entity<StockMovement>().Property(x => x.QuantityChange).HasPrecision(12, 3);
        b.Entity<RecipeLine>().Property(x => x.Quantity).HasPrecision(10, 3);
        b.Entity<MenuItem>().Property(x => x.Price).HasPrecision(10, 2);
        b.Entity<Sale>().Property(x => x.Total).HasPrecision(12, 2);
        b.Entity<SaleLine>().Property(x => x.UnitPrice).HasPrecision(10, 2);
        b.Entity<PurchaseLine>().Property(x => x.Quantity).HasPrecision(12, 3);
        b.Entity<PurchaseLine>().Property(x => x.UnitCost).HasPrecision(10, 2);
        b.Entity<WasteRecord>().Property(x => x.Quantity).HasPrecision(12, 3);
    }
}
