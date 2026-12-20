using FonTrack.Web.Models.Entities;
using FonTrack.Web.Services;

namespace FonTrack.Web.Models;

public record Holding(VwFundDetail Fund, Position Balance)
{
    public decimal? Value => Balance.Units * Fund.CurrentPrice;
    public decimal? OpenProfit => Value - Balance.Cost;
}

public record PortfolioDetails(Portfolio Portfolio, List<Transaction> History,
    List<VwFundDetail> Funds, Dictionary<int, Position> Positions)
{
    public int Version => History.Select(t => t.TransactionId).DefaultIfEmpty().Max();
    public List<Holding> Open => Funds.Where(f => Positions.TryGetValue(f.FundId, out var p) && p.Units > 0)
        .Select(f => new Holding(f, Positions[f.FundId])).ToList();
    public decimal? Value => Open.Any(h => h.Value is null) ? null : Open.Sum(h => h.Value);
    public decimal Cost => Positions.Values.Sum(p => p.Cost);
    public decimal Realized => Positions.Values.Sum(p => p.Realized);
    public decimal? Unrealized => Value - Cost;
    public decimal? Profit => Realized + Unrealized;
}
