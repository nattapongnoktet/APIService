using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class MasterRoom
{
    public string? Id { get; set; }

    public string? RoomName { get; set; }

    public string? ResidenceId { get; set; }

    public string? BuildingId { get; set; }

    public string? RoomType { get; set; }

    public string? RoomSize { get; set; }

    public decimal? Price { get; set; }

    public string? LimitPerson { get; set; }

    public int? StatusAvailable { get; set; }

    public string? Floor { get; set; }

    public string? UserId { get; set; }

    public int? IsActive { get; set; }

    public int? IsDelete { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UserCreate { get; set; }

    public int? UserUpdate { get; set; }
}
