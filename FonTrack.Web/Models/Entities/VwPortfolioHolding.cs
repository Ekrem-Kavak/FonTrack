using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class VwPortfolioHolding
{
    public int UserId { get; set; }

    public int PortfolioId { get; set; }

    public string PortfolioName { get; set; } = null!;

    public int FundId { get; set; }

    public string FundCode { get; set; } = null!;

    public string FundName { get; set; } = null!;

    public decimal? TotalQuantity { get; set; }
}
