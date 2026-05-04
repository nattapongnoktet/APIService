using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class MasterUser
{
    public string RowId { get; set; } = null!;

    public int? CardId { get; set; }

    public string? Nationality { get; set; }

    public string? UserName { get; set; }

    public string? RoleId { get; set; }

    public string? Name { get; set; }

    public string? Surname { get; set; }

    public string? Gender { get; set; }

    public DateTime? Bod { get; set; }

    public string? Tel { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public string? Address { get; set; }

    public string? Soi { get; set; }

    public string? Road { get; set; }

    public string? SubDistrict { get; set; }

    public string? District { get; set; }

    public string? Province { get; set; }

    public int? PostalCode { get; set; }

    public string? LineId { get; set; }

    public int? IsActive { get; set; }

    public int? IsDelete { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserCreate { get; set; }

    public int? UserUpdate { get; set; }
}
