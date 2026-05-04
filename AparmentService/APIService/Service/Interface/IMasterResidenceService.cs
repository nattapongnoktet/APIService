using APIService.Models;

namespace APIService.Service.Interface;

/// <summary>
/// Interface for MasterResidence business logic and validation
/// </summary>
public interface IMasterResidenceService
{
    /// <summary>
    /// Get all residences
    /// </summary>
    Task<IEnumerable<MasterResidenceResponseDto>> GetAllResidencesAsync();

    /// <summary>
    /// Get residence by ID with validation
    /// </summary>
    Task<MasterResidenceResponseDto?> GetResidenceByIdAsync(string id);

    /// <summary>
    /// Create new residence with validation
    /// </summary>
    Task<MasterResidenceResponseDto?> CreateResidenceAsync(CreateMasterResidenceDto createDto);

    /// <summary>
    /// Update residence with partial update and validation
    /// </summary>
    Task<MasterResidenceResponseDto?> UpdateResidenceAsync(string id, UpdateMasterResidenceDto updateDto);

    /// <summary>
    /// Delete residence with validation
    /// </summary>
    Task<bool> DeleteResidenceAsync(string id);
}
