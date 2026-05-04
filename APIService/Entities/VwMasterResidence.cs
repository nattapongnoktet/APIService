using System;
using System.Collections.Generic;

namespace APIService.Entities;

public partial class VwMasterResidence
{
    public string Id { get; set; } = null!;

    public string? ResidenceTh { get; set; }

    public string? ResidenceEng { get; set; }

    public string? ResidenceType { get; set; }

    public string? OwnerId { get; set; }

    public string? Address { get; set; }

    public string? Soi { get; set; }

    public string? Road { get; set; }

    public string? SubDistrict { get; set; }

    public string? District { get; set; }

    public string? Province { get; set; }

    public int? PostalCode { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public string? Tel { get; set; }

    public string? Email { get; set; }

    public string? BillingDay { get; set; }

    public string? PaymentLastDay { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDelete { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserCreate { get; set; }

    public string? UserUpdate { get; set; }
}
