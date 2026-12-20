using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class VwPortfolioValue
{
    public int UserId { get; set; }

    public int PortfolioId { get; set; }

    public string PortfolioName { get; set; } = null!;

    public long FundCount { get; set; }

    public decimal? TotalPortfolioValue { get; set; }
}
