using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class User
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<FundAnalysis> FundAnalyses { get; set; } = new List<FundAnalysis>();

    public virtual ICollection<FundManager> FundManagerAssignedByNavigations { get; set; } = new List<FundManager>();

    public virtual ICollection<FundManager> FundManagerUsers { get; set; } = new List<FundManager>();

    public virtual ICollection<Portfolio> Portfolios { get; set; } = new List<Portfolio>();

    public virtual Role Role { get; set; } = null!;
}
