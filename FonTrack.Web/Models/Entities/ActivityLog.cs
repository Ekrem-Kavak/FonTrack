using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class ActivityLog
{
    public long LogId { get; set; }

    public int UserId { get; set; }

    public string Action { get; set; } = null!;

    public string EntityName { get; set; } = null!;

    public long? EntityId { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
