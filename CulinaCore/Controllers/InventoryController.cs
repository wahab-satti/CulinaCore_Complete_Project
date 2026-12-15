using CulinaCore.Data;
using CulinaCore.Models;
using CulinaCore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers;

[Authorize]
public class InventoryController(
    AppDbContext db,
    InventoryService inventory
) : Controller
{
    private static readonly string[] AllowedUnits =
        ["kg", "g", "L", "ml", "each"];

    [HttpGet]
    public async Task<IActionResult> Index(string? q, string? status)
    {
        var list = await db.Ingredients
            .Include(x => x.Batches)
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Name)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(q))
        {
            list = list.Where(x =>
                x.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                x.Sku.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (status == "low")
            list = list.Where(x => x.OnHand < x.ParLevel).ToList();

        if (status == "expiry")
            list = list.Where(x => x.Batches.Any(b =>
                b.Quantity > 0 &&
                b.ExpiryDate <= DateTime.Today.AddDays(5)))
                .ToList();

        ViewBag.Status = status;
        ViewBag.Query = q;
        return View(list);
    }

    [HttpGet]
    [Authorize(Roles = "Administrator,Inventory Manager,Restaurant Manager")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrator,Inventory Manager,Restaurant Manager")]
    public async Task<IActionResult> Create(
        string name,
        string category,
        string unit,
        decimal parLevel,
        decimal unitCost,
        string? supplier,
        decimal initialQuantity,
        DateTime? expiryDate)
    {
        name = (name ?? "").Trim();
        supplier = string.IsNullOrWhiteSpace(supplier)
            ? "Local supplier"
            : supplier.Trim();

        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
        {
            TempData["Error"] = "Enter an ingredient name up to 100 characters.";
            return RedirectToAction(nameof(Create));
        }

        if (string.IsNullOrWhiteSpace(category) || category.Length > 50)
        {
            TempData["Error"] = "Choose an ingredient category.";
            return RedirectToAction(nameof(Create));
        }

        if (!AllowedUnits.Contains(unit))
        {
            TempData["Error"] = "Choose a supported stock unit.";
            return RedirectToAction(nameof(Create));
        }

        if (parLevel < 0 || unitCost < 0 || initialQuantity < 0)
        {
            TempData["Error"] = "Par level, unit cost, and starting stock cannot be negative.";
            return RedirectToAction(nameof(Create));
        }

        if (supplier.Length > 100)
        {
            TempData["Error"] = "Supplier name must be 100 characters or fewer.";
            return RedirectToAction(nameof(Create));
        }

        if (initialQuantity > 0 &&
            (!expiryDate.HasValue || expiryDate.Value.Date < DateTime.Today))
        {
            TempData["Error"] = "For starting stock, enter an expiry date that is today or later.";
            return RedirectToAction(nameof(Create));
        }

        var ingredient = new Ingredient
        {
            Sku = $"ING-MAN-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            Name = name,
            Category = category,
            Unit = unit,
            ParLevel = parLevel,
            UnitCost = unitCost,
            Supplier = supplier
        };

        await using var transaction = await db.Database.BeginTransactionAsync();

        db.Ingredients.Add(ingredient);
        await db.SaveChangesAsync();

        if (initialQuantity > 0)
        {
            await inventory.ReceiveAsync(
                ingredient.Id,
                initialQuantity,
                unitCost,
                expiryDate!.Value,
                User.Identity!.Name!);
        }

        db.AuditEvents.Add(new AuditEvent
        {
            UserEmail = User.Identity!.Name!,
            Action = "Ingredient created",
            Details = $"{ingredient.Sku} · {ingredient.Name}"
        });

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Success"] = $"{ingredient.Name} was added to inventory.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Administrator,Inventory Manager,Restaurant Manager")]
    public async Task<IActionResult> Adjust()
    {
        ViewBag.Ingredients = await db.Ingredients
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrator,Inventory Manager,Restaurant Manager")]
    public async Task<IActionResult> Adjust(
        int ingredientId,
        decimal quantityChange,
        string note)
    {
        try
        {
            await inventory.AdjustAsync(
                ingredientId,
                quantityChange,
                "Manual adjustment",
                note ?? "",
                User.Identity!.Name!);

            TempData["Success"] = "Stock adjustment recorded.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Movements()
    {
        var movements = await db.StockMovements
            .Include(x => x.Ingredient)
            .OrderByDescending(x => x.CreatedAt)
            .Take(200)
            .ToListAsync();

        return View(movements);
    }

    [HttpGet]
    [Authorize(Roles = "Administrator,Inventory Manager,Restaurant Manager")]
    public async Task<IActionResult> Waste()
    {
        ViewBag.Ingredients = await db.Ingredients
            .OrderBy(x => x.Name)
            .ToListAsync();

        ViewBag.Records = await db.WasteRecords
            .Include(x => x.Ingredient)
            .OrderByDescending(x => x.CreatedAt)
            .Take(50)
            .ToListAsync();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrator,Inventory Manager,Restaurant Manager")]
    public async Task<IActionResult> RecordWaste(
        int ingredientId,
        decimal quantity,
        string reason)
    {
        try
        {
            if (quantity <= 0)
                throw new InvalidOperationException(
                    "Waste quantity must be greater than zero.");

            await inventory.AdjustAsync(
                ingredientId,
                -quantity,
                "Waste",
                reason,
                User.Identity!.Name!);

            db.WasteRecords.Add(new WasteRecord
            {
                IngredientId = ingredientId,
                Quantity = quantity,
                Reason = reason,
                RecordedBy = User.Identity!.Name!
            });

            await db.SaveChangesAsync();
            TempData["Success"] = "Waste record saved and stock updated.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Waste));
    }
}