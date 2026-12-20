using FonTrack.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FonTrack.Web.Controllers;

[Authorize(Roles = "Admin,FundManager,User")]
public class FundController(FonTrackDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var funds = await context.VwFundDetails.AsNoTracking()
            .Where(f => f.IsActive == true)
            .OrderBy(f => f.FundCode)
            .ToListAsync();

        ViewBag.TotalFunds = funds.Count;
        ViewBag.TotalCategories = funds.Select(f => f.CategoryName).Distinct().Count();
        ViewBag.TotalPrices = await context.FundPrices.CountAsync();
        return View(funds);
    }
}
