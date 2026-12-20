using FonTrack.Web.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public static class Membership
{
    public static void AddFonTrackAccounts(this IServiceCollection services)
    {
        services.Configure<MvcOptions>(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(o =>
            {
                o.LoginPath = "/Account/Login";
                o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                o.ExpireTimeSpan = TimeSpan.FromHours(2);
                o.Events.OnRedirectToAccessDenied = c =>
                {
                    c.Response.StatusCode = 403;
                    return Task.CompletedTask;
                };
                o.Events.OnValidatePrincipal = async c =>
                {
                    var db = c.HttpContext.RequestServices.GetRequiredService<FonTrackDbContext>();
                    var id = int.Parse(c.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!);
                    var role = c.Principal!.FindFirstValue(ClaimTypes.Role);
                    if (!await db.Users.AnyAsync(u => u.UserId == id && u.IsActive == true && u.Role.RoleName == role))
                        c.RejectPrincipal();
                };
            });
        services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser().Build());
    }
}
