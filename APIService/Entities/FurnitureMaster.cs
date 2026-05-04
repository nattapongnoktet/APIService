using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class FurnitureMaster
{
    public int RowId { get; set; }

    public int? FurnitureId { get; set; }

    public int? FurnitureType { get; set; }

    public string? FurnitureName { get; set; }

    public string? RoomUse { get; set; }

    public decimal? Price { get; set; }

    public string? Model { get; set; }

    public int? Status { get; set; }

    public int? IsActive { get; set; }

    public int? IsDelete { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UserCreate { get; set; }

    public int? UserUpdate { get; set; }
}
