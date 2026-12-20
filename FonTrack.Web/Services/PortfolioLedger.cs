using FonTrack.Web.Models.Entities;

namespace FonTrack.Web.Services;

public sealed class Position
{
    public decimal Units { get; private set; }
    public decimal Cost { get; private set; }
    public decimal Average => Units == 0 ? 0 : Cost / Units;
    public decimal Realized { get; private set; }

    // İşlem sırasında yuvarlama yapılmaz. Son satışta tüm kalan maliyet kapatılır.
    public bool Apply(Transaction item)
    {
        if (item.Quantity <= 0 || item.UnitPrice <= 0) return false;
        if (item.TransactionType == "BUY")
        {
            Cost += item.Quantity * item.UnitPrice;
            Units += item.Quantity;
            return true;
        }
        if (item.TransactionType != "SELL" || item.Quantity > Units) return false;
        var soldCost = item.Quantity == Units ? Cost : Average * item.Quantity;
        Realized += item.Quantity * item.UnitPrice - soldCost;
        Cost -= soldCost;
        Units -= item.Quantity;
        return true;
    }
}

public static class PortfolioLedger
{
    // Aynı tarihte önce kaydedilen işlem önce işlenir. Geriye dönük kayıt
    // daha sonraki herhangi bir satışta bakiyeyi negatife düşüremez.
    public static Dictionary<int, Position>? Calculate(IEnumerable<Transaction> items)
    {
        var positions = new Dictionary<int, Position>();
        foreach (var item in items.OrderBy(x => x.TransactionDate)
                 .ThenBy(x => x.TransactionId == 0 ? long.MaxValue : x.TransactionId))
        {
            if (!positions.TryGetValue(item.FundId, out var position))
                positions[item.FundId] = position = new Position();
            if (!position.Apply(item)) return null;
        }
        return positions;
    }
}
