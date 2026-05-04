using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class MasterCar
{
    public int RowId { get; set; }

    public int? CarId { get; set; }

    public int? UserId { get; set; }

    public string? CarNo { get; set; }

    public int? CarProvince { get; set; }

    public int? CarType { get; set; }

    public string? Brand { get; set; }

    public string? Model { get; set; }

    public string? CarColor { get; set; }

    public int? IsActive { get; set; }

    public int? IsDelete { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UserCreate { get; set; }

    public int? UserUpdate { get; set; }
}
