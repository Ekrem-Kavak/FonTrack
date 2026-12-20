using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class FundPrice
{
    public int PriceId { get; set; }

    public int FundId { get; set; }

    public DateTime PriceDate { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual Fund Fund { get; set; } = null!;
}
