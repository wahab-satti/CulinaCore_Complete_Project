using CulinaCore.Data;
using CulinaCore.Models;
using CulinaCore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers;

[Authorize]
public class SalesController(AppDbContext db, InventoryService inventory) : Controller
{
    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        var start = from?.Date ?? DateTime.Today.AddDays(-30); var end = (to?.Date ?? DateTime.Today).AddDays(1);
        ViewBag.From=start.ToString("yyyy-MM-dd"); ViewBag.To=end.AddDays(-1).ToString("yyyy-MM-dd");
        ViewBag.Menu=await db.MenuItems.Where(x=>x.Available).OrderBy(x=>x.Name).ToListAsync();
        return View(await db.Sales.Include(x=>x.Lines).ThenInclude(x=>x.MenuItem).Where(x=>x.SoldAt>=start&&x.SoldAt<end).OrderByDescending(x=>x.SoldAt).ToListAsync());
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Administrator,Restaurant Manager,Cashier / Sales Clerk")]
    public async Task<IActionResult> Record(int menuItemId, int quantity, string servicePeriod)
    {
        try { await inventory.RecordSaleAsync(menuItemId,quantity,servicePeriod,User.Identity!.Name!); TempData["Success"]="Sale saved; recipe stock usage was recorded."; }
        catch(Exception ex) { TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
