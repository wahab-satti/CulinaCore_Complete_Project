using CulinaCore.Data;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Services;

public class RecommendationService(AppDbContext db)
{
    public async Task<List<string>> GetAsync()
    {
        var ingredients = await db.Ingredients.Include(x => x.Batches).Include(x => x.RecipeLines).ThenInclude(x => x.MenuItem).ToListAsync();
        var suggestions = new List<string>();
        foreach (var x in ingredients)
        {
            var onHand = x.Batches.Sum(b => b.Quantity);
            if (onHand < x.ParLevel) suggestions.Add($"Reorder {x.Name}: {onHand:0.###} {x.Unit} on hand against a par level of {x.ParLevel:0.###} {x.Unit}. Suggested top-up: {x.ParLevel - onHand:0.###} {x.Unit}.");
            foreach (var batch in x.Batches.Where(b => b.Quantity > 0 && b.ExpiryDate.Date <= DateTime.Today.AddDays(5)))
            {
                var dishes = x.RecipeLines.Select(r => r.MenuItem.Name).Take(3).ToList();
                suggestions.Add($"Expiry attention: {batch.Quantity:0.###} {x.Unit} of {x.Name} in lot {batch.LotCode} expires {batch.ExpiryDate:dd MMM yyyy}. Recipes using it: {(dishes.Count == 0 ? "none linked" : string.Join(", ", dishes))}.");
            }
        }
        return suggestions;
    }
}
