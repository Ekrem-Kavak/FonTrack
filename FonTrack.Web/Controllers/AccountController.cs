using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using FonTrack.Web.Data;
using FonTrack.Web.Models.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FonTrack.Web.Controllers;

public class AccountController(FonTrackDbContext db) : Controller
{
    private readonly PasswordHasher<User> hasher = new();

    [AllowAnonymous, HttpGet]
    public IActionResult Login() => View("Access", false);

    [AllowAnonymous, HttpGet]
    public IActionResult Register() => View("Access", true);

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Register(string first, string last, string email, string password)
    {
        if (!ModelState.IsValid || first.Length > 80 || last.Length > 80 ||
            email.Length > 254 || !new EmailAddressAttribute().IsValid(email.Trim()) ||
            password.Length is < 10 or > 128)
            return ErrorPage(true, "Alanları ve parola uzunluğunu kontrol edin.");

        var person = new User { FirstName = first.Trim(), LastName = last.Trim(),
            Email = email.Trim().ToLowerInvariant(), IsActive = true,
            RoleId = await db.Roles.Where(r => r.RoleName == "User").Select(r => r.RoleId).SingleAsync() };
        person.PasswordHash = hasher.HashPassword(person, password);
        db.Users.Add(person);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException e) when (e.InnerException is MySql.Data.MySqlClient.MySqlException { Number: 1062 })
        { return ErrorPage(true, "Bu e-posta zaten kayıtlı."); }
        TempData["Notice"] = "Kayıt tamamlandı. Giriş yapabilirsiniz.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        const string message = "E-posta veya parola hatalı ya da hesap kapalı.";
        if (!ModelState.IsValid || password.Length > 128) return ErrorPage(false,message);
        var address = email.Trim().ToLowerInvariant();
        var u = await db.Users.Include(x => x.Role).SingleOrDefaultAsync(x => x.Email == address);
        if (u?.IsActive != true || hasher.VerifyHashedPassword(u,u.PasswordHash,password) == PasswordVerificationResult.Failed)
            return ErrorPage(false,message);
        var identity = new ClaimsIdentity(new[] {
            new Claim(ClaimTypes.NameIdentifier,u.UserId.ToString()),
            new Claim(ClaimTypes.Name,u.FirstName),
            new Claim(ClaimTypes.Role,u.Role.RoleName)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToAction("Index","Panel");
    }

    private IActionResult ErrorPage(bool register,string message)
    {
        ViewBag.Error = message;
        return View("Access", register);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}
