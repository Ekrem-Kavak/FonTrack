using System.Security.Claims;
using FonTrack.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FonTrack.Web.Controllers;

public record UserRow(int Id, string FirstName, string LastName, string Email, string RoleName);

[Authorize(Roles = "Admin")]
public class UsersController(FonTrackDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Users.AsNoTracking().OrderBy(u => u.Email)
            .Select(u => new UserRow(u.UserId, u.FirstName, u.LastName, u.Email, u.Role.RoleName))
            .ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Change(int id, string role)
    {
        if (!ModelState.IsValid || role is not ("User" or "FundManager")) return BadRequest();
        if (id.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();

        await using var tx = await db.Database.BeginTransactionAsync();
        var person = await db.Users.Include(u => u.Role).SingleOrDefaultAsync(u => u.UserId == id);
        if (person == null) return NotFound();
        if (person.Role.RoleName == "Admin") return Forbid();
        if (person.Role.RoleName != role)
        {
            person.Role = await db.Roles.SingleAsync(r => r.RoleName == role);
            // Kullanıcı yeniden yönetici olsa bile eski yetkiler kendiliğinden açılmaz.
            if (role == "User")
            {
                var assignments = await db.FundManagers.Where(m => m.UserId == id).ToListAsync();
                foreach (var assignment in assignments) assignment.IsActive = false;
            }
            await db.SaveChangesAsync();
        }
        await tx.CommitAsync();
        TempData["Message"] = $"{person.Email} için rol kaydedildi. Rol değiştiyse kullanıcı yeniden giriş yapmalı.";
        return RedirectToAction(nameof(Index));
    }
}
