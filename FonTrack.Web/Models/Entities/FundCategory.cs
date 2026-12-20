using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class FundCategory
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Fund> Funds { get; set; } = new List<Fund>();
}
