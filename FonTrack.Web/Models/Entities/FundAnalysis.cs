using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class FundAnalysis
{
    public int AnalysisId { get; set; }

    public int FundId { get; set; }

    public int AuthorId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? PublishedAt { get; set; }

    public virtual User Author { get; set; } = null!;

    public virtual Fund Fund { get; set; } = null!;
}
