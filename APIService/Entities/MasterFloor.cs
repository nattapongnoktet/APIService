using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class MasterFloor
{
    public string Id { get; set; } = null!;

    public string? Floor { get; set; }

    public string? BuildingId { get; set; }

    public string? ResidenceId { get; set; }

    public int? Room { get; set; }

    public int? IsActive { get; set; }

    public int? IsDelete { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UserCreate { get; set; }

    public int? UserUpdate { get; set; }
}
