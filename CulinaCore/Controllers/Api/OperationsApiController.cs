using CulinaCore.Data;
using CulinaCore.Models;
using CulinaCore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers.Api;

[ApiController,Route("api/v1"),Authorize]
public class OperationsApiController(AppDbContext db,InventoryService inventory,RecommendationService recommendations,GeminiService gemini) : ControllerBase
{
    [HttpPost("sales"),Authorize(Roles="Administrator,Restaurant Manager,Cashier / Sales Clerk")]
    public async Task<IActionResult> Sale([FromBody]SaleRequest req){try{await inventory.RecordSaleAsync(req.MenuItemId,req.Quantity,req.ServicePeriod,User.Identity!.Name!);return Ok(new{message="Sale saved and stock usage recorded."});}catch(Exception ex){return BadRequest(new{error=ex.Message});}}
    [HttpGet("reports/sales")] public async Task<IActionResult> Sales([FromQuery]DateTime? from,[FromQuery]DateTime? to){var start=from?.Date??DateTime.Today.AddDays(-7);var end=(to?.Date??DateTime.Today).AddDays(1);var rows=await db.Sales.Where(x=>x.SoldAt>=start&&x.SoldAt<end).GroupBy(x=>x.SoldAt.Date).Select(g=>new{date=g.Key,sales=g.Count(),revenue=g.Sum(x=>x.Total)}).OrderBy(x=>x.date).ToListAsync();return Ok(rows);}
    [HttpGet("recommendations")] public async Task<IActionResult> Recommendations()=>Ok(await recommendations.GetAsync());
    [HttpPost("assistant/messages")] public async Task<IActionResult> Ask([FromBody]QuestionRequest req,CancellationToken token){if(string.IsNullOrWhiteSpace(req.Question)||req.Question.Length>1000)return BadRequest(new{error="Question must be between 1 and 1,000 characters."});var inv=await db.Ingredients.Include(x=>x.Batches).ToListAsync(token);var context=string.Join("; ",inv.Select(x=>$"{x.Name}: {x.Batches.Sum(b=>b.Quantity):0.###} {x.Unit} available, par {x.ParLevel:0.###}"));return Ok(new{answer=await gemini.AskAsync(req.Question,context,token),generatedAt=DateTime.UtcNow});}
}
public record SaleRequest(int MenuItemId,int Quantity,string ServicePeriod="Dinner");
public record QuestionRequest(string Question);
