using APIService.Entities;
using APIService.Models;
using System.Reflection;

namespace APIService.Helpers;

/// <summary>
/// Helper class for mapping between entities and DTOs
/// </summary>
public static class MappingHelper
{
    /// <summary>
    /// Map MasterResidence entity to response DTO
    /// </summary>
    public static MasterResidenceResponseDto ToResponseDto(this MasterResidence entity)
    {
        if (entity == null)
            return null!;

        return new MasterResidenceResponseDto
        {
            Id = entity.Id,
            ResidenceTh = entity.ResidenceTh,
            ResidenceEng = entity.ResidenceEng,
            ResidenceType = entity.ResidenceType,
            OwnerId = entity.OwnerId,
            Address = entity.Address,
            Soi = entity.Soi,
            Road = entity.Road,
            SubDistrict = entity.SubDistrict,
            District = entity.District,
            Province = entity.Province,
            PostalCode = entity.PostalCode,
            Latitude = entity.Latitude,
            Longitude = entity.Longitude,
            Tel = entity.Tel,
            Email = entity.Email,
            BillingDay = entity.BillingDay,
            PaymentLastDay = entity.PaymentLastDay,
            IsActive = entity.IsActive,
            CreateDate = entity.CreateDate,
            UpdateDate = entity.UpdateDate
        };
    }

    /// <summary>
    /// Map CreateMasterResidenceDto to entity
    /// </summary>
    public static MasterResidence ToEntity(this CreateMasterResidenceDto dto)
    {
        if (dto == null)
            return null!;

        return new MasterResidence
        {
            ResidenceTh = dto.ResidenceTh,
            ResidenceEng = dto.ResidenceEng,
            ResidenceType = dto.ResidenceType,
            OwnerId = dto.OwnerId,
            Address = dto.Address,
            Soi = dto.Soi,
            Road = dto.Road,
            SubDistrict = dto.SubDistrict,
            District = dto.District,
            Province = dto.Province,
            PostalCode = dto.PostalCode,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            Tel = dto.Tel,
            Email = dto.Email,
            BillingDay = dto.BillingDay,
            PaymentLastDay = dto.PaymentLastDay,
            IsActive = dto.IsActive
        };
    }

    /// <summary>
    /// Update entity with only non-null values from DTO (partial update)
    /// </summary>
    public static void UpdateFromDto(this MasterResidence entity, UpdateMasterResidenceDto dto)
    {
        if (entity == null || dto == null)
            return;

        // Update only non-null properties from DTO
        if (dto.ResidenceTh != null) entity.ResidenceTh = dto.ResidenceTh;
        if (dto.ResidenceEng != null) entity.ResidenceEng = dto.ResidenceEng;
        if (dto.ResidenceType != null) entity.ResidenceType = dto.ResidenceType;
        if (dto.OwnerId != null) entity.OwnerId = dto.OwnerId;
        if (dto.Address != null) entity.Address = dto.Address;
        if (dto.Soi != null) entity.Soi = dto.Soi;
        if (dto.Road != null) entity.Road = dto.Road;
        if (dto.SubDistrict != null) entity.SubDistrict = dto.SubDistrict;
        if (dto.District != null) entity.District = dto.District;
        if (dto.Province != null) entity.Province = dto.Province;
        if (dto.PostalCode.HasValue) entity.PostalCode = dto.PostalCode;
        if (dto.Latitude != null) entity.Latitude = dto.Latitude;
        if (dto.Longitude != null) entity.Longitude = dto.Longitude;
        if (dto.Tel != null) entity.Tel = dto.Tel;
        if (dto.Email != null) entity.Email = dto.Email;
        if (dto.BillingDay != null) entity.BillingDay = dto.BillingDay;
        if (dto.PaymentLastDay != null) entity.PaymentLastDay = dto.PaymentLastDay;
        if (dto.IsActive.HasValue) entity.IsActive = dto.IsActive;
    }
}
