using System.Globalization;
using System.Security.Claims;
using FonTrack.Web.Data;
using FonTrack.Web.Models;
using FonTrack.Web.Models.Entities;
using FonTrack.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FonTrack.Web.Controllers;

[Authorize(Roles = "User")]
public class PortfolioController(FonTrackDbContext db) : Controller
{
    private int Owner => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Details(int id)
    {
        var owner = Owner;
        var portfolio = await db.Portfolios.AsNoTracking()
            .SingleOrDefaultAsync(p => p.PortfolioId == id && p.UserId == owner);
        if (portfolio is null) return NotFound();
        var history = await db.Transactions.AsNoTracking().Include(t => t.Fund)
            .Where(t => t.PortfolioId == id)
            .OrderByDescending(t => t.TransactionDate).ThenByDescending(t => t.TransactionId).ToListAsync();
        var positions = PortfolioLedger.Calculate(history);
        if (positions is null) return Conflict("İşlem geçmişinde geçersiz bir satış var.");
        var funds = await db.VwFundDetails.AsNoTracking().OrderBy(f => f.FundCode).ToListAsync();
        return View(new PortfolioDetails(portfolio, history, funds, positions));
    }

    [HttpGet]
    public async Task<IActionResult> Prices(int fund)
    {
        var prices = await db.FundPrices.AsNoTracking()
            .Where(p => p.FundId == fund && p.Fund.IsActive == true)
            .OrderByDescending(p => p.PriceDate)
            .Select(p => new { p.PriceId, p.PriceDate, p.UnitPrice }).ToListAsync();
        return Json(prices.Select(p => new { id = p.PriceId, date = p.PriceDate.ToString("dd.MM.yyyy"), price = p.UnitPrice }));
    }

    [HttpPost]
    public async Task<IActionResult> Trade(int id, int fund, int priceId, string side, string quantity, int? version)
    {
        IActionResult Back(string message, bool success = false)
        {
            TempData[success ? "Success" : "TradeError"] = message;
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!ModelState.IsValid || version is null || side is not ("BUY" or "SELL") ||
            string.IsNullOrWhiteSpace(quantity) || quantity.Length > 21 ||
            !decimal.TryParse(quantity.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var units) || units <= 0 ||
            units >= 100000000000000m || decimal.Round(units, 6) != units)
            return Back("Pozitif bir adet girin. En fazla 6 ondalık basamak kullanabilirsiniz.");

        var owner = Owner;
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted);
        // Aynı portföy için eşzamanlı istekleri sıraya al.
        var owned = await db.Portfolios.FromSqlInterpolated(
            $"SELECT * FROM portfolios WHERE portfolio_id={id} AND user_id={owner} FOR UPDATE")
            .AsNoTracking().ToListAsync();
        if (owned.Count == 0) return NotFound();
        var history = await db.Transactions.AsNoTracking().Where(t => t.PortfolioId == id).ToListAsync();
        if (history.Select(t => t.TransactionId).DefaultIfEmpty().Max() != version)
            return Back("Portföy değişti. Son işlemi kontrol edip gerekirse tekrar deneyin.");

        // Fiyatı ve tarihi sunucudan oku. Tarayıcı yalnızca fiyat kaydını seçer.
        var quote = await db.FundPrices.AsNoTracking().SingleOrDefaultAsync(p =>
            p.PriceId == priceId && p.FundId == fund && p.Fund.IsActive == true);
        if (quote == null) return Back("Seçili fon için geçerli bir fiyat tarihi seçin.");
        var trade = new Transaction
        {
            PortfolioId = id, FundId = fund, TransactionType = side, Quantity = units,
            UnitPrice = quote.UnitPrice, TransactionDate = quote.PriceDate
        };
        if (PortfolioLedger.Calculate(history.Append(trade)) == null)
            return Back("Yetersiz pay. Bu işlem, seçilen tarihte veya sonraki bir satışta bakiyeyi eksiye düşürüyor.");

        db.Transactions.Add(trade);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Back(side == "BUY" ? "Alış kaydedildi." : "Satış kaydedildi.", true);
    }
}
