using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class MasterBuilding
{
    public string Id { get; set; } = null!;

    public string? BuildingName { get; set; }

    public int? ResidenceId { get; set; }

    public int? Floor { get; set; }

    public int? Room { get; set; }

    public int? IsActive { get; set; }

    public int? IsDelete { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UserCreate { get; set; }

    public int? UserUpdate { get; set; }
}
