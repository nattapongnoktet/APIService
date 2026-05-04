using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class UserMapping
{
    public string Id { get; set; } = null!;

    public string? UserId { get; set; }

    public string? ResidenceId { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDelete { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserCreate { get; set; }

    public string? UserUpdate { get; set; }
}
