using CulinaCore.Data;
using CulinaCore.Models;
using CulinaCore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers.Api;

[ApiController,Route("api/v1/inventory"),Authorize]
public class InventoryApiController(AppDbContext db,InventoryService inventory) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery]string? q,[FromQuery]string? status){var rows=await db.Ingredients.Include(x=>x.Batches).OrderBy(x=>x.Name).ToListAsync(); if(!string.IsNullOrWhiteSpace(q))rows=rows.Where(x=>x.Name.Contains(q,StringComparison.OrdinalIgnoreCase)).ToList(); if(status=="low")rows=rows.Where(x=>x.OnHand<x.ParLevel).ToList();return Ok(rows.Select(x=>new{x.Id,x.Sku,x.Name,x.Category,x.Unit,x.ParLevel,OnHand=x.OnHand,Low=x.OnHand<x.ParLevel,Batches=x.Batches.Select(b=>new{b.LotCode,b.Quantity,b.ExpiryDate})}));}
    [HttpGet("alerts")] public async Task<IActionResult> Alerts(){var rows=await db.Ingredients.Include(x=>x.Batches).ToListAsync();return Ok(rows.SelectMany(x=>x.Batches.Where(b=>b.Quantity>0&&b.ExpiryDate<=DateTime.Today.AddDays(5)).Select(b=>new{ingredient=x.Name,b.LotCode,b.Quantity,x.Unit,b.ExpiryDate})).ToList());}
    [HttpPost("adjustments"),Authorize(Roles="Administrator,Inventory Manager,Restaurant Manager")]
    public async Task<IActionResult> Adjust([FromBody]AdjustmentRequest request){try{await inventory.AdjustAsync(request.IngredientId,request.QuantityChange,"API adjustment",request.Note,User.Identity!.Name!);return Ok(new{message="Adjustment recorded."});}catch(Exception ex){return BadRequest(new{error=ex.Message});}}
}
public record AdjustmentRequest(int IngredientId,decimal QuantityChange,string Note="");
