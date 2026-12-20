using System.Security.Claims;
using FonTrack.Web.Data;
using FonTrack.Web.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FonTrack.Web.Controllers;

[Authorize(Roles="Admin,FundManager,User")]
public class PanelController(FonTrackDbContext db) : Controller
{
    private int Uid => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        var id = Uid;
        if (User.IsInRole("User"))
            return View(await db.Portfolios.Where(p=>p.UserId==id).OrderBy(p=>p.PortfolioName).ToListAsync());
        var funds = db.Funds.Where(f=>f.IsActive==true);
        if(User.IsInRole("Admin"))
            ViewBag.Managers = await db.Users.Where(u=>u.Role.RoleName=="FundManager" && u.IsActive==true)
                .Select(u=>new {u.UserId,u.Email}).ToDictionaryAsync(u=>u.UserId,u=>u.Email);
        else
            funds = funds.Where(f=>db.FundManagers.Any(m=>m.FundId==f.FundId && m.UserId==id && m.IsActive==true));
        ViewBag.Funds = await funds.OrderBy(f=>f.FundCode).ToDictionaryAsync(f=>f.FundId,f=>f.FundCode);
        return View(new List<Portfolio>());
    }

    private IActionResult Notice(string message)
    {
        TempData["Message"]=message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost,Authorize(Roles="User")]
    public async Task<IActionResult> Save(int id,string name)
    {
        if(!ModelState.IsValid || string.IsNullOrWhiteSpace(name) || name.Length>120)
            return Notice("Geçerli bir portföy adı girin.");
        var uid=Uid;
        Portfolio? p;
        if(id==0) {
            p=new Portfolio {UserId=uid};
            db.Portfolios.Add(p);
        } else {
            p=await db.Portfolios.SingleOrDefaultAsync(x=>x.PortfolioId==id && x.UserId==uid);
            if(p==null) return NotFound();
        }
        p.PortfolioName=name.Trim();
        try {await db.SaveChangesAsync();}
        catch(DbUpdateException e) when(e.InnerException is MySql.Data.MySqlClient.MySqlException { Number:1062 })
        {return Notice("Bu portföy adı zaten kullanılıyor.");}
        return Notice("Portföy kaydedildi.");
    }

    [HttpPost,Authorize(Roles="User")]
    public async Task<IActionResult> Delete(int id)
    {
        var uid=Uid;
        var p=await db.Portfolios.SingleOrDefaultAsync(x=>x.PortfolioId==id && x.UserId==uid);
        if(p==null) return NotFound();
        if(await db.Transactions.AnyAsync(t=>t.PortfolioId==id))
            return Notice("İşlem geçmişi olan portföy silinemez.");
        db.Remove(p);
        await db.SaveChangesAsync();
        return Notice("Portföy silindi.");
    }

    [HttpPost,Authorize(Roles="Admin")]
    public async Task<IActionResult> Assign(int manager,int fund)
    {
        if(!await db.Users.AnyAsync(u=>u.UserId==manager && u.Role.RoleName=="FundManager" && u.IsActive==true)
            || !await db.Funds.AnyAsync(f=>f.FundId==fund && f.IsActive==true)) return BadRequest();
        var m=await db.FundManagers.SingleOrDefaultAsync(x=>x.FundId==fund && x.UserId==manager);
        if(m==null) {
            m=new FundManager {UserId=manager,FundId=fund};
            db.Add(m);
        }
        m.AssignedBy=Uid;
        m.IsActive=true;
        m.AssignedAt=DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Notice("Fon atandı.");
    }

    [HttpPost,Authorize(Roles="FundManager")]
    public async Task<IActionResult> Price(int fund,DateTime date,string price)
    {
        var uid=Uid;
        if(!await db.FundManagers.AnyAsync(m=>m.UserId==uid && m.FundId==fund && m.IsActive==true && m.Fund.IsActive==true))
            return Forbid();
        if(!ModelState.IsValid || date.Year<1000 || date.Date>DateTime.UtcNow.AddHours(3).Date ||
            !decimal.TryParse(price.Replace(',','.'),System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture,out var value) ||
            value<=0 || value>=1000000000000m || decimal.Round(value,8)!=value)
            return Notice("Tarihi ve fiyatı kontrol edin.");
        db.Add(new FundPrice{FundId=fund,PriceDate=date.Date,UnitPrice=value});
        try {await db.SaveChangesAsync();}
        catch(DbUpdateException e) when(e.InnerException is MySql.Data.MySqlClient.MySqlException { Number:1062 })
        {return Notice("Bu tarih için fiyat zaten var.");}
        return Notice("Fiyat eklendi.");
    }

    [HttpGet]
    public async Task<IActionResult> Quote(int fund)
    {
        var row=await db.VwFundDetails.Where(f=>f.FundId==fund && f.IsActive==true)
            .Select(f=>new { f.CurrentPrice,f.LastPriceDate }).SingleOrDefaultAsync();
        return Json(new { text = row?.CurrentPrice is decimal p ?
            $"{row.LastPriceDate:dd.MM.yyyy} · {p.ToString("0.00######", System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))} TL" : "Fiyat yok" });
    }
}
