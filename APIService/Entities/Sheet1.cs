using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class Sheet1
{
    public double? TambonId { get; set; }

    public string? TambonThai { get; set; }

    public string? TambonEng { get; set; }

    public string? TambonThaiShort { get; set; }

    public string? TambonEngShort { get; set; }

    public double? PostCodeMain { get; set; }

    public double? DistrictId { get; set; }

    public string? DistrictThai { get; set; }

    public string? DistrictEng { get; set; }

    public string? DistrictThaiShort { get; set; }

    public string? DistrictEngShort { get; set; }

    public double? ProvinceId { get; set; }

    public string? ProvinceThai { get; set; }

    public string? ProvinceEng { get; set; }

    public string? Zone { get; set; }
}
