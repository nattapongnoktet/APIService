using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class MasterZipCode
{
    public int RowId { get; set; }

    public int? TambonId { get; set; }

    public string? TambonThai { get; set; }

    public string? TambonEng { get; set; }

    public int? DistrictId { get; set; }

    public string? DistrictThai { get; set; }

    public string? DistrictEng { get; set; }

    public int? ProvinceId { get; set; }

    public string? ProvinceThai { get; set; }

    public string? ProvinceEng { get; set; }

    public int? ZipCode { get; set; }

    public string? Zone { get; set; }

    public int? IsActive { get; set; }

    public int? IsDelete { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UserCreate { get; set; }

    public int UserUpdate { get; set; }
}
