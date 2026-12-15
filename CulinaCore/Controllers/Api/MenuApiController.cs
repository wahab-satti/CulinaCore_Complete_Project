using CulinaCore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers.Api;

[ApiController,Route("api/v1/menu-items"),Authorize]
public class MenuApiController(AppDbContext db) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery]string? q,[FromQuery]string? category,[FromQuery]int page=1,[FromQuery]int pageSize=25)
    {
        page=Math.Max(1,page); pageSize=Math.Clamp(pageSize,1,100);
        var query=db.MenuItems.Include(x=>x.RecipeLines).ThenInclude(x=>x.Ingredient).AsQueryable();
        if(!string.IsNullOrWhiteSpace(q))query=query.Where(x=>x.Name.Contains(q)||x.Sku.Contains(q)); if(!string.IsNullOrWhiteSpace(category))query=query.Where(x=>x.Category==category);
        var canViewCost=User.IsInRole("Administrator")||User.IsInRole("Restaurant Manager");
        var total=await query.CountAsync(); var rows=await query.OrderBy(x=>x.Name).Skip((page-1)*pageSize).Take(pageSize).Select(x=>new {x.Id,x.Sku,x.Name,x.Category,x.Price,x.Available,RecipeCost=canViewCost?(decimal?)x.RecipeLines.Sum(r=>r.Quantity*r.Ingredient.UnitCost):null}).ToListAsync();
        return Ok(new{page,pageSize,total,items=rows});
    }
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id){var x=await db.MenuItems.Include(x=>x.RecipeLines).ThenInclude(x=>x.Ingredient).FirstOrDefaultAsync(x=>x.Id==id);if(x==null)return NotFound(new{error="Menu item not found."});var canViewCost=User.IsInRole("Administrator")||User.IsInRole("Restaurant Manager");return Ok(new{id=x.Id,x.Sku,x.Name,x.Category,x.Description,x.Price,x.Available,x.PrepMinutes,RecipeCost=canViewCost?x.RecipeCost:(decimal?)null,Recipe=x.RecipeLines.Select(r=>new{ingredient=r.Ingredient.Name,r.Quantity,r.Unit,unitCost=canViewCost?(decimal?)r.Ingredient.UnitCost:null})});}
}
