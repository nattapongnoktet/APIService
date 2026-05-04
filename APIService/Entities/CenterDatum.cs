using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class CenterDatum
{
    public string Id { get; set; } = null!;

    public string? TypeData { get; set; }

    public string? DataName { get; set; }

    public string? DataDesription { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDelete { get; set; }
}
