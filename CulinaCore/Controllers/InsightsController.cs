using CulinaCore.Data;
using CulinaCore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers;

[Authorize]
public class InsightsController(AppDbContext db, RecommendationService recommendations) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Recommendations=await recommendations.GetAsync();
        ViewBag.Waste=await db.WasteRecords.Include(x=>x.Ingredient).OrderByDescending(x=>x.CreatedAt).Take(30).ToListAsync();
        ViewBag.Audit=await db.AuditEvents.OrderByDescending(x=>x.CreatedAt).Take(30).ToListAsync();
        ViewBag.Daily=await db.Sales.Where(x=>x.SoldAt>=DateTime.Today.AddDays(-7)).GroupBy(x=>x.SoldAt.Date).Select(g=>new {Date=g.Key,Total=g.Sum(x=>x.Total)}).OrderBy(x=>x.Date).ToListAsync();
        return View();
    }
}
