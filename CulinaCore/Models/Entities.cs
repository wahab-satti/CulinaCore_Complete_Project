using System.ComponentModel.DataAnnotations;

namespace CulinaCore.Models;

public class AppUser
{
    public int Id { get; set; }
    [Required, MaxLength(80)] public string Name { get; set; } = "";
    [Required, MaxLength(120)] public string Email { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    [Required, MaxLength(40)] public string Role { get; set; } = "Kitchen Staff";
    public bool Active { get; set; } = true;
}

public class Ingredient
{
    public int Id { get; set; }
    [Required, MaxLength(20)] public string Sku { get; set; } = "";
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(50)] public string Category { get; set; } = "Pantry";
    [MaxLength(20)] public string Unit { get; set; } = "kg";
    public decimal ParLevel { get; set; }
    public decimal UnitCost { get; set; }
    [MaxLength(100)] public string Supplier { get; set; } = "Local supplier";
    public ICollection<StockBatch> Batches { get; set; } = new List<StockBatch>();
    public ICollection<RecipeLine> RecipeLines { get; set; } = new List<RecipeLine>();
    public decimal OnHand => Batches.Sum(x => x.Quantity);
}

public class MenuItem
{
    public int Id { get; set; }
    [Required, MaxLength(20)] public string Sku { get; set; } = "";
    [Required, MaxLength(120)] public string Name { get; set; } = "";
    [Required, MaxLength(40)] public string Category { get; set; } = "Dish";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int PrepMinutes { get; set; } = 20;
    public bool Available { get; set; } = true;
    public int Yield { get; set; } = 1;
    public ICollection<RecipeLine> RecipeLines { get; set; } = new List<RecipeLine>();
    public decimal RecipeCost => RecipeLines.Sum(x => x.Quantity * x.Ingredient.UnitCost);
}

public class RecipeLine
{
    public int Id { get; set; }
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    public decimal Quantity { get; set; }
    [MaxLength(20)] public string Unit { get; set; } = "g";
}

public class StockBatch
{
    public int Id { get; set; }
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    [Required, MaxLength(40)] public string LotCode { get; set; } = "";
    public decimal Quantity { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.Today;
    public DateTime ExpiryDate { get; set; } = DateTime.Today.AddDays(14);
}

public class StockMovement
{
    public int Id { get; set; }
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    public decimal QuantityChange { get; set; }
    [Required, MaxLength(40)] public string Type { get; set; } = "Adjustment";
    [MaxLength(240)] public string Note { get; set; } = "";
    [MaxLength(120)] public string UserEmail { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class Sale
{
    public int Id { get; set; }
    public DateTime SoldAt { get; set; } = DateTime.Now;
    [MaxLength(40)] public string ServicePeriod { get; set; } = "Dinner";
    [MaxLength(120)] public string EnteredBy { get; set; } = "";
    public decimal Total { get; set; }
    public ICollection<SaleLine> Lines { get; set; } = new List<SaleLine>();
}

public class SaleLine
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class PurchaseOrder
{
    public int Id { get; set; }
    [MaxLength(30)] public string OrderNumber { get; set; } = "";
    [MaxLength(100)] public string Supplier { get; set; } = "";
    [MaxLength(30)] public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ReceivedAt { get; set; }
    [MaxLength(120)] public string CreatedBy { get; set; } = "";
    public ICollection<PurchaseLine> Lines { get; set; } = new List<PurchaseLine>();
}

public class PurchaseLine
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public DateTime ExpiryDate { get; set; }
}

public class WasteRecord
{
    public int Id { get; set; }
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    public decimal Quantity { get; set; }
    [MaxLength(100)] public string Reason { get; set; } = "Expired";
    [MaxLength(120)] public string RecordedBy { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class AuditEvent
{
    public int Id { get; set; }
    [MaxLength(120)] public string UserEmail { get; set; } = "";
    [MaxLength(100)] public string Action { get; set; } = "";
    [MaxLength(240)] public string Details { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
