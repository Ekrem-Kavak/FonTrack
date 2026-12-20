using System;
using System.Collections.Generic;

namespace FonTrack.Web.Models.Entities;

public partial class Favorite
{
    public int FavoriteId { get; set; }

    public int UserId { get; set; }

    public int FundId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Fund Fund { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
