using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class Fund
{
    public int FundId { get; set; }

    public int CategoryId { get; set; }

    public string FundCode { get; set; } = null!;

    public string FundName { get; set; } = null!;

    public string ManagementCompany { get; set; } = null!;

    public sbyte? RiskLevel { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual FundCategory Category { get; set; } = null!;

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<FundAnalysis> FundAnalyses { get; set; } = new List<FundAnalysis>();

    public virtual ICollection<FundManager> FundManagers { get; set; } = new List<FundManager>();

    public virtual ICollection<FundPrice> FundPrices { get; set; } = new List<FundPrice>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
