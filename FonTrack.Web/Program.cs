using FonTrack.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection bulunamadı. Proje klasöründe python3 baglanti.py komutunu çalıştırın.");
builder.Services.AddDbContext<FonTrackDbContext>(options => options.UseMySQL(connectionString));
builder.Services.AddFonTrackAccounts();

var app = builder.Build();
// Yalnızca yerel terminalden ilk yönetici hesabını seçmek için.
if (args.Length > 0 && args[0] == "--ilk-admin")
{
    if (!app.Environment.IsDevelopment() || args.Length != 2)
        throw new InvalidOperationException("Geliştirme ortamında tek bir kayıtlı e-posta girin.");
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<FonTrackDbContext>();
    await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
    var adminId = await db.Roles.Where(r => r.RoleName == "Admin").Select(r => r.RoleId).SingleAsync();
    if (await db.Users.AnyAsync(u => u.RoleId == adminId))
    {
        Console.WriteLine("Sistemde zaten bir admin var. Değişiklik yapılmadı.");
        return;
    }
    var email = args[1].Trim().ToLowerInvariant();
    var account = await db.Users.SingleOrDefaultAsync(u => u.Email == email && u.IsActive == true);
    if (account == null)
    {
        Console.WriteLine("Bu e-postayla aktif hesap bulunamadı. Önce kayıt olun.");
        return;
    }
    account.RoleId = adminId;
    await db.SaveChangesAsync();
    await tx.CommitAsync();
    Console.WriteLine("İlk admin atandı. Uygulamayı başlatıp yeniden giriş yapın.");
    return;
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets().AllowAnonymous();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.Run();
