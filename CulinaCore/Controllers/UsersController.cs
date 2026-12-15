using CulinaCore.Data;
using CulinaCore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Controllers;

[Authorize(Roles="Administrator")]
public class UsersController(AppDbContext db,IPasswordHasher<AppUser> hasher) : Controller
{
    private static readonly string[] Roles=["Administrator","Restaurant Manager","Inventory Manager","Kitchen Staff","Cashier / Sales Clerk"];
    public async Task<IActionResult> Index(){ViewBag.Roles=Roles;return View(await db.Users.OrderBy(x=>x.Name).ToListAsync());}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name,string email,string password,string role)
    {
        email=(email??"").Trim().ToLowerInvariant(); name=(name??"").Trim();
        if(string.IsNullOrWhiteSpace(name)||!email.Contains('@')||password.Length<10||!Roles.Contains(role)){TempData["Error"]="Enter a name, valid email, password of at least 10 characters, and a supported role.";return RedirectToAction(nameof(Index));}
        if(await db.Users.AnyAsync(x=>x.Email==email)){TempData["Error"]="That email already has an account.";return RedirectToAction(nameof(Index));}
        var user=new AppUser{Name=name,Email=email,Role=role};user.PasswordHash=hasher.HashPassword(user,password);db.Users.Add(user);db.AuditEvents.Add(new(){UserEmail=User.Identity!.Name!,Action="User created",Details=$"{email} · {role}"});await db.SaveChangesAsync();TempData["Success"]="Staff account created.";return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id,string role,bool active)
    {
        var user=await db.Users.FindAsync(id);if(user==null)return NotFound();if(!Roles.Contains(role)){TempData["Error"]="Select one of the supported roles.";return RedirectToAction(nameof(Index));}if(user.Id==int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value)&&!active){TempData["Error"]="You cannot deactivate your own account.";return RedirectToAction(nameof(Index));}
        user.Role=role;user.Active=active;db.AuditEvents.Add(new(){UserEmail=User.Identity!.Name!,Action="User access updated",Details=$"{user.Email} · {role} · {(active?"active":"inactive")}"});await db.SaveChangesAsync();return RedirectToAction(nameof(Index));
    }
}
