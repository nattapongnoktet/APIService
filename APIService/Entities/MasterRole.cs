using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class MasterRole
{
    public int RowId { get; set; }

    public string? RoleId { get; set; }

    public string? RoleName { get; set; }

    public int? IsActive { get; set; }

    public int? IsDelete { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserCreate { get; set; }

    public string? UserUpdate { get; set; }
}
