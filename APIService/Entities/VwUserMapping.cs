using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class VwUserMapping
{
    public string Id { get; set; } = null!;

    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public string? FullName { get; set; }

    public string? ResidenceId { get; set; }

    public string? ResidenceTh { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDelete { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserCreate { get; set; }

    public string? UserUpdate { get; set; }
}
