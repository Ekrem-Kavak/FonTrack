using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class Transaction
{
    public int TransactionId { get; set; }

    public int PortfolioId { get; set; }

    public int FundId { get; set; }

    public string TransactionType { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public DateTime TransactionDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Fund Fund { get; set; } = null!;

    public virtual Portfolio Portfolio { get; set; } = null!;
}
