using CulinaCore.Data;
using CulinaCore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers;

[Authorize]
public class AssistantController(
    AppDbContext db,
    GeminiService gemini,
    RecommendationService recommendations
) : Controller
{
    private sealed record ProductTrend(
        string Name,
        int CurrentWeekUnits,
        int PreviousWeekUnits,
        decimal EightWeekAverage,
        decimal CurrentWeekRevenue);

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ask(
        string question,
        CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            TempData["Answer"] = "Enter a question first.";
            return RedirectToAction(nameof(Index));
        }

        var cleanQuestion = question.Trim();
        var today = DateTime.Today;

        // Monday of the current week.
        var thisWeekStart = today.AddDays(
            -(((int)today.DayOfWeek + 6) % 7));

        var historyStart = thisWeekStart.AddDays(-56);
        var currentWeekEnd = today.AddDays(1);

        // Compare the same number of days from last week.
        var daysElapsed = (today - thisWeekStart).Days + 1;
        var previousWeekStart = thisWeekStart.AddDays(-7);
        var previousWeekSameDaysEnd =
            previousWeekStart.AddDays(daysElapsed);

        var ingredients = await db.Ingredients
            .Include(x => x.Batches)
            .ToListAsync(token);

        var menu = await db.MenuItems
            .Include(x => x.RecipeLines)
            .ThenInclude(x => x.Ingredient)
            .ToListAsync(token);

        var sales = await db.Sales
            .Include(x => x.Lines)
            .ThenInclude(x => x.MenuItem)
            .Where(x =>
                x.SoldAt >= historyStart &&
                x.SoldAt < currentWeekEnd)
            .ToListAsync(token);

        var canViewFinancials =
            User.IsInRole("Administrator") ||
            User.IsInRole("Restaurant Manager");

        var saleLines = sales
            .SelectMany(sale => sale.Lines.Select(line => new
            {
                SaleDate = sale.SoldAt.Date,
                MenuItemName = line.MenuItem.Name,
                line.Quantity,
                Revenue = line.Quantity * line.UnitPrice
            }))
            .ToList();

        var productTrends = menu
            .Select(item =>
            {
                var itemSales = saleLines
                    .Where(line => line.MenuItemName == item.Name)
                    .ToList();

                var currentWeekUnits = itemSales
                    .Where(line =>
                        line.SaleDate >= thisWeekStart &&
                        line.SaleDate < currentWeekEnd)
                    .Sum(line => line.Quantity);

                var previousWeekUnits = itemSales
                    .Where(line =>
                        line.SaleDate >= previousWeekStart &&
                        line.SaleDate < previousWeekSameDaysEnd)
                    .Sum(line => line.Quantity);

                var eightWeekUnits = itemSales
                    .Where(line =>
                        line.SaleDate >= historyStart &&
                        line.SaleDate < thisWeekStart)
                    .Sum(line => line.Quantity);

                var currentWeekRevenue = canViewFinancials
                    ? itemSales
                        .Where(line =>
                            line.SaleDate >= thisWeekStart &&
                            line.SaleDate < currentWeekEnd)
                        .Sum(line => line.Revenue)
                    : 0m;

                return new ProductTrend(
                    item.Name,
                    currentWeekUnits,
                    previousWeekUnits,
                    eightWeekUnits / 8m,
                    currentWeekRevenue);
            })
            .ToList();

        // Include products selling now and products with strong historical demand.
        var selectedTrends = productTrends
            .OrderByDescending(x => x.CurrentWeekUnits)
            .Take(15)
            .Concat(productTrends
                .OrderByDescending(x => x.EightWeekAverage)
                .Take(15))
            .DistinctBy(x => x.Name)
            .Take(25)
            .ToList();

        var trendLines = selectedTrends.Select(trend =>
        {
            var text =
                $"{trend.Name}: {trend.CurrentWeekUnits} units this week to date; " +
                $"{trend.PreviousWeekUnits} units on the same days last week; " +
                $"{trend.EightWeekAverage:0.0} average units per full week " +
                "over the previous eight weeks.";

            if (canViewFinancials)
                text += $" Current week-to-date revenue: PKR {trend.CurrentWeekRevenue:0}.";

            return text;
        });

        var lowStock = ingredients
            .Where(ingredient =>
                ingredient.Batches.Sum(batch => batch.Quantity) <
                ingredient.ParLevel)
            .Select(ingredient =>
                $"{ingredient.Name}: " +
                $"{ingredient.Batches.Sum(batch => batch.Quantity):0.###} " +
                $"{ingredient.Unit} on hand; par level " +
                $"{ingredient.ParLevel:0.###} {ingredient.Unit}.")
            .Take(20)
            .ToList();

        var expiringBatches = ingredients
            .SelectMany(ingredient => ingredient.Batches
                .Where(batch =>
                    batch.Quantity > 0 &&
                    batch.ExpiryDate.Date <= today.AddDays(7))
                .Select(batch =>
                    $"{ingredient.Name}: {batch.Quantity:0.###} " +
                    $"{ingredient.Unit} in lot {batch.LotCode}, " +
                    $"expires {batch.ExpiryDate:dd MMM yyyy}."))
            .Take(20)
            .ToList();

        var systemSuggestions = await recommendations.GetAsync();

        var context =
            "The user wants to plan this week's restaurant priorities. " +
            "Recommend up to three practical priorities. Use the sales trend, " +
            "low-stock list, expiry list, and application suggestions as evidence. " +
            "Treat seeded sales as demonstration data, not verified real sales. " +
            "Do not invent numbers or claim to perform actions.\n\n" +

            "SALES: Current week-to-date compared with the same days last week. " +
            "Also includes the average per full week across the previous eight weeks.\n" +
            string.Join("\n", trendLines) + "\n\n" +

            "LOW-STOCK INGREDIENTS:\n" +
            (lowStock.Count == 0
                ? "None."
                : string.Join("\n", lowStock)) + "\n\n" +

            "BATCHES EXPIRING WITHIN SEVEN DAYS:\n" +
            (expiringBatches.Count == 0
                ? "None."
                : string.Join("\n", expiringBatches)) + "\n\n" +

            "APPLICATION SUGGESTIONS:\n" +
            (systemSuggestions.Count == 0
                ? "None."
                : string.Join("\n", systemSuggestions.Take(15)));

        TempData["Question"] = cleanQuestion;
        TempData["Answer"] = await gemini.AskAsync(
            cleanQuestion,
            context,
            token);

        return RedirectToAction(nameof(Index));
    }
}