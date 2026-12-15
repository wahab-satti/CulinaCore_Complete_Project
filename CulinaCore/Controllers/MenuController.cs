using CulinaCore.Data;
using CulinaCore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers;

[Authorize]
public class MenuController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q, string? category) => View(await db.MenuItems.Include(x => x.RecipeLines).ThenInclude(x => x.Ingredient).Where(x => (q == null || x.Name.Contains(q) || x.Sku.Contains(q)) && (category == null || x.Category == category)).OrderBy(x => x.Category).ThenBy(x => x.Name).ToListAsync());
    [Authorize(Roles = "Administrator,Restaurant Manager")]
    public async Task<IActionResult> Edit(int? id) { ViewBag.Ingredients = await db.Ingredients.OrderBy(x => x.Name).ToListAsync(); return View(id.HasValue ? await db.MenuItems.Include(x => x.RecipeLines).FirstOrDefaultAsync(x => x.Id == id) : new MenuItem()); }
    [Authorize(Roles = "Administrator,Restaurant Manager")]
    public async Task<IActionResult> Recipe(int id)
    {
        var item=await db.MenuItems.Include(x=>x.RecipeLines).ThenInclude(x=>x.Ingredient).FirstOrDefaultAsync(x=>x.Id==id);
        if(item==null)return NotFound(); ViewBag.Ingredients=await db.Ingredients.OrderBy(x=>x.Name).ToListAsync(); return View(item);
    }
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Administrator,Restaurant Manager")]
    public async Task<IActionResult> SaveRecipe(int id,int[] ingredientIds,decimal[] quantities)
    {
        var item=await db.MenuItems.Include(x=>x.RecipeLines).FirstOrDefaultAsync(x=>x.Id==id); if(item==null)return NotFound();
        if(ingredientIds.Length==0||ingredientIds.Length!=quantities.Length||quantities.Any(q=>q<=0)||ingredientIds.Distinct().Count()!=ingredientIds.Length){TempData["Error"]="Add at least one ingredient with a positive quantity; each ingredient may appear once.";return RedirectToAction(nameof(Recipe),new{id});}
        var valid=await db.Ingredients.Where(x=>ingredientIds.Contains(x.Id)).Select(x=>x.Id).ToListAsync(); if(valid.Count!=ingredientIds.Length){TempData["Error"]="One or more selected ingredients are invalid.";return RedirectToAction(nameof(Recipe),new{id});}
        db.RecipeLines.RemoveRange(item.RecipeLines);
        for(var i=0;i<ingredientIds.Length;i++){var unit=await db.Ingredients.Where(x=>x.Id==ingredientIds[i]).Select(x=>x.Unit).SingleAsync();db.RecipeLines.Add(new RecipeLine{MenuItemId=id,IngredientId=ingredientIds[i],Quantity=quantities[i],Unit=unit});}
        db.AuditEvents.Add(new(){UserEmail=User.Identity!.Name!,Action="Recipe updated",Details=item.Name});await db.SaveChangesAsync();TempData["Success"]="Recipe saved. Future sales will use the updated ingredient quantities.";return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrator,Restaurant Manager")]
    public async Task<IActionResult> Save(MenuItem model)
    {
        if (model.Price <= 0 || string.IsNullOrWhiteSpace(model.Name)) { ModelState.AddModelError("", "Enter a product name and positive selling price."); ViewBag.Ingredients = await db.Ingredients.ToListAsync(); return View("Edit", model); }
        if (model.Id == 0) { model.Sku = $"MENU-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}"; db.MenuItems.Add(model); }
        else { var saved = await db.MenuItems.FindAsync(model.Id); if (saved == null) return NotFound(); saved.Name=model.Name; saved.Category=model.Category; saved.Description=model.Description; saved.Price=model.Price; saved.PrepMinutes=model.PrepMinutes; saved.Available=model.Available; }
        await db.SaveChangesAsync();
        db.AuditEvents.Add(new() { UserEmail=User.Identity!.Name!, Action="Menu update", Details=model.Name }); await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
