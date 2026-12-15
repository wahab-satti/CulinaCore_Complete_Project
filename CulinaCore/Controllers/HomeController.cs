using CulinaCore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers;

[Authorize]
public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.MenuCount = await db.MenuItems.CountAsync(x => x.Available);
        ViewBag.IngredientCount = await db.Ingredients.CountAsync();
        ViewBag.LowStock = await db.Ingredients.Include(x => x.Batches).CountAsync(x => x.Batches.Sum(b => b.Quantity) < x.ParLevel);
        ViewBag.Expiry = await db.StockBatches.Include(x => x.Ingredient).CountAsync(x => x.Quantity > 0 && x.ExpiryDate <= DateTime.Today.AddDays(5));
        ViewBag.SalesToday = await db.Sales.Where(x => x.SoldAt.Date == DateTime.Today).SumAsync(x => (decimal?)x.Total) ?? 0;
        ViewBag.RecentSales = await db.Sales.Include(x => x.Lines).ThenInclude(x => x.MenuItem).OrderByDescending(x => x.SoldAt).Take(7).ToListAsync();
        ViewBag.TopItems = await db.SaleLines.Include(x => x.MenuItem).GroupBy(x => x.MenuItem.Name).Select(g => new { Name = g.Key, Quantity = g.Sum(x => x.Quantity) }).OrderByDescending(x => x.Quantity).Take(5).ToListAsync();
        return View();
    }
    public IActionResult Error() => View();
}
