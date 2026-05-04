namespace APIService.Models;

/// <summary>
/// DTO for creating a new MasterResidence
/// </summary>
public class CreateMasterResidenceDto
{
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
}

/// <summary>
/// DTO for updating MasterResidence (partial update support)
/// </summary>
public class UpdateMasterResidenceDto
{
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
}

/// <summary>
/// DTO for MasterResidence response (excludes internal fields)
/// </summary>
public class MasterResidenceResponseDto
{
    public string? Id { get; set; }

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

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }
}
