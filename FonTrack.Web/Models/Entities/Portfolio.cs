using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class Portfolio
{
    public int PortfolioId { get; set; }

    public int UserId { get; set; }

    public string PortfolioName { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User User { get; set; } = null!;
}
