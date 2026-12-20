using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class VwFundDetail
{
    public int FundId { get; set; }

    public string FundCode { get; set; } = null!;

    public string FundName { get; set; } = null!;

    public string CategoryName { get; set; } = null!;

    public string ManagementCompany { get; set; } = null!;

    public sbyte? RiskLevel { get; set; }

    public bool? IsActive { get; set; }

    public decimal? CurrentPrice { get; set; }

    public DateTime? LastPriceDate { get; set; }
}
