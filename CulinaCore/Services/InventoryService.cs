using CulinaCore.Data;
using CulinaCore.Models;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Services;

public class InventoryService(AppDbContext db)
{
    public async Task AdjustAsync(int ingredientId, decimal change, string type, string note, string user)
    {
        var ingredient = await db.Ingredients.Include(x => x.Batches).FirstOrDefaultAsync(x => x.Id == ingredientId)
            ?? throw new InvalidOperationException("Ingredient not found.");
        if (change < 0 && ingredient.OnHand < -change) throw new InvalidOperationException("The adjustment would make stock negative.");
        if (change > 0) db.StockBatches.Add(new StockBatch { IngredientId = ingredientId, LotCode = $"ADJ-{DateTime.Now:yyMMddHHmmss}", Quantity = change, ExpiryDate = DateTime.Today.AddDays(14) });
        else if (change < 0) await ConsumeAsync(ingredient, -change);
        db.StockMovements.Add(new StockMovement { IngredientId = ingredientId, QuantityChange = change, Type = type, Note = note, UserEmail = user });
        await db.SaveChangesAsync();
    }

    public async Task RecordSaleAsync(int menuItemId, int quantity, string service, string user)
    {
        if (quantity < 1 || quantity > 1000) throw new InvalidOperationException("Quantity must be between 1 and 1,000.");
        var item = await db.MenuItems.Include(x => x.RecipeLines).ThenInclude(x => x.Ingredient).ThenInclude(x => x.Batches).FirstOrDefaultAsync(x => x.Id == menuItemId)
            ?? throw new InvalidOperationException("Menu item not found.");
        if (!item.Available) throw new InvalidOperationException("This menu item is currently unavailable.");
        foreach (var line in item.RecipeLines)
        {
            var needed = line.Quantity * quantity;
            if (line.Ingredient.OnHand < needed) throw new InvalidOperationException($"Insufficient {line.Ingredient.Name}: need {needed:0.###} {line.Unit}, have {line.Ingredient.OnHand:0.###}.");
        }
        await using var transaction = await db.Database.BeginTransactionAsync();
        var sale = new Sale { SoldAt = DateTime.Now, ServicePeriod = service, EnteredBy = user, Total = item.Price * quantity, Lines = new List<SaleLine> { new() { MenuItemId = item.Id, Quantity = quantity, UnitPrice = item.Price } } };
        db.Sales.Add(sale);
        await db.SaveChangesAsync();
        foreach (var line in item.RecipeLines)
        {
            await ConsumeAsync(line.Ingredient, line.Quantity * quantity);
            db.StockMovements.Add(new StockMovement { IngredientId = line.IngredientId, QuantityChange = -line.Quantity * quantity, Type = "Sale usage", Note = $"Sale {sale.Id}: {item.Name} × {quantity}", UserEmail = user });
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task ReceiveAsync(int ingredientId, decimal quantity, decimal unitCost, DateTime expiry, string user)
    {
        if (quantity <= 0 || quantity > 100000) throw new InvalidOperationException("Enter a valid received quantity.");
        if (expiry.Date < DateTime.Today) throw new InvalidOperationException("Expiry date cannot be in the past.");
        var ingredient = await db.Ingredients.FindAsync(ingredientId) ?? throw new InvalidOperationException("Ingredient not found.");
        ingredient.UnitCost = unitCost;
        db.StockBatches.Add(new StockBatch { IngredientId = ingredientId, LotCode = $"RCV-{DateTime.Now:yyMMddHHmmss}", Quantity = quantity, ExpiryDate = expiry, ReceivedAt = DateTime.Today });
        db.StockMovements.Add(new StockMovement { IngredientId = ingredientId, QuantityChange = quantity, Type = "Receiving", Note = "Purchase delivery received", UserEmail = user });
        await db.SaveChangesAsync();
    }

    private async Task ConsumeAsync(Ingredient ingredient, decimal quantity)
    {
        var batches = await db.StockBatches.Where(x => x.IngredientId == ingredient.Id && x.Quantity > 0).OrderBy(x => x.ExpiryDate).ToListAsync();
        foreach (var batch in batches)
        {
            var used = Math.Min(quantity, batch.Quantity);
            batch.Quantity -= used;
            quantity -= used;
            if (quantity <= 0) return;
        }
        if (quantity > 0) throw new InvalidOperationException($"Insufficient stock for {ingredient.Name}.");
    }
}
