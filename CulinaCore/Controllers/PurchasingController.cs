using CulinaCore.Data;
using CulinaCore.Models;
using CulinaCore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers;

[Authorize]
public class PurchasingController(AppDbContext db, InventoryService inventory) : Controller
{
    public async Task<IActionResult> Index() => View(await db.PurchaseOrders.Include(x=>x.Lines).ThenInclude(x=>x.Ingredient).OrderByDescending(x=>x.CreatedAt).ToListAsync());
    [Authorize(Roles="Administrator,Inventory Manager,Restaurant Manager")]
    public async Task<IActionResult> Create() { ViewBag.Ingredients=await db.Ingredients.OrderBy(x=>x.Name).ToListAsync(); return View(); }
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Administrator,Inventory Manager,Restaurant Manager")]
    public async Task<IActionResult> Create(int ingredientId, decimal quantity, decimal unitCost, DateTime expiryDate)
    {
        var ingredient=await db.Ingredients.FindAsync(ingredientId); if(ingredient==null||quantity<=0){TempData["Error"]="Select an ingredient and enter a valid quantity.";return RedirectToAction(nameof(Create));}
        var order=new PurchaseOrder { OrderNumber=$"PO-{DateTime.Now:yyMMdd-HHmmss}",Supplier=ingredient.Supplier,Status=User.IsInRole("Restaurant Manager")||User.IsInRole("Administrator")?"Approved":"Pending",CreatedBy=User.Identity!.Name!,Lines=new List<PurchaseLine>{new(){IngredientId=ingredientId,Quantity=quantity,UnitCost=unitCost,ExpiryDate=expiryDate}}};
        db.PurchaseOrders.Add(order); db.AuditEvents.Add(new(){UserEmail=User.Identity!.Name!,Action="Purchase order created",Details=order.OrderNumber}); await db.SaveChangesAsync(); TempData["Success"]=$"Order {order.OrderNumber} created."; return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Administrator,Restaurant Manager")]
    public async Task<IActionResult> Approve(int id, bool approve)
    {
        var order=await db.PurchaseOrders.FindAsync(id); if(order==null)return NotFound(); if(order.Status!="Pending") {TempData["Error"]="Only pending orders can be reviewed.";return RedirectToAction(nameof(Index));}
        order.Status=approve?"Approved":"Rejected"; db.AuditEvents.Add(new(){UserEmail=User.Identity!.Name!,Action=approve?"Purchase approved":"Purchase rejected",Details=order.OrderNumber}); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Administrator,Inventory Manager,Restaurant Manager")]
    public async Task<IActionResult> Receive(int id)
    {
        var order=await db.PurchaseOrders.Include(x=>x.Lines).FirstOrDefaultAsync(x=>x.Id==id); if(order==null)return NotFound(); if(order.Status!="Approved"){TempData["Error"]="Only approved orders can be received.";return RedirectToAction(nameof(Index));}
        foreach(var line in order.Lines) await inventory.ReceiveAsync(line.IngredientId,line.Quantity,line.UnitCost,line.ExpiryDate,User.Identity!.Name!);
        order.Status="Received"; order.ReceivedAt=DateTime.Now; await db.SaveChangesAsync(); TempData["Success"]="Delivery received and stock batches recorded."; return RedirectToAction(nameof(Index));
    }
}
