using APIService.Entities;
using APIService.Models;
using APIService.Repository.Interface;
using APIService.Service.Interface;
using APIService.Helpers;

namespace APIService.Service;

/// <summary>
/// Service for MasterResidence business logic and validation
/// </summary>
public class MasterResidenceService : IMasterResidenceService
{
    private readonly IMasterResidenceRepository _repository;
    private readonly ILogger<MasterResidenceService> _logger;

    public MasterResidenceService(
        IMasterResidenceRepository repository,
        ILogger<MasterResidenceService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get all residences
    /// </summary>
    public async Task<IEnumerable<MasterResidenceResponseDto>> GetAllResidencesAsync()
    {
        try
        {
            var residences = await _repository.GetAllAsync();

            if (residences == null)
            {
                _logger.LogWarning("GetAllAsync returned null from repository");
                return new List<MasterResidenceResponseDto>();
            }

            var responseDtos = residences
                .Where(r => r != null)
                .Select(r => r.ToResponseDto())
                .ToList();

            _logger.LogInformation($"Retrieved {responseDtos.Count} residences");
            return responseDtos;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting all residences");
            throw;
        }
    }

    /// <summary>
    /// Get residence by ID with validation
    /// </summary>
    public async Task<MasterResidenceResponseDto?> GetResidenceByIdAsync(string id)
    {
        try
        {
            // Validate ID
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger.LogWarning("GetResidenceByIdAsync called with null or empty ID");
                throw new ArgumentException("ID cannot be null or empty", nameof(id));
            }

            var residence = await _repository.GetByIdAsync(id);

            if (residence == null)
            {
                _logger.LogWarning($"Residence with ID '{id}' not found");
                return null;
            }

            var responseDto = residence.ToResponseDto();
            _logger.LogInformation($"Retrieved residence with ID '{id}'");
            return responseDto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occurred while getting residence with ID '{id}'");
            throw;
        }
    }

    /// <summary>
    /// Create new residence with validation
    /// </summary>
    public async Task<MasterResidenceResponseDto?> CreateResidenceAsync(CreateMasterResidenceDto createDto)
    {
        try
        {
            // Validate DTO
            if (createDto == null)
            {
                _logger.LogWarning("CreateResidenceAsync called with null DTO");
                throw new ArgumentNullException(nameof(createDto), "Create DTO cannot be null");
            }

            // Business logic validation
            if (string.IsNullOrWhiteSpace(createDto.ResidenceTh) && string.IsNullOrWhiteSpace(createDto.ResidenceEng))
            {
                _logger.LogWarning("CreateResidenceAsync: Both ResidenceTh and ResidenceEng are empty");
                throw new ArgumentException("Either ResidenceTh or ResidenceEng must be provided");
            }

            if (createDto.PostalCode.HasValue && (createDto.PostalCode < 0 || createDto.PostalCode > 999999))
            {
                _logger.LogWarning($"CreateResidenceAsync: Invalid postal code {createDto.PostalCode}");
                throw new ArgumentException("PostalCode must be between 0 and 999999");
            }

            // Map to entity
            var residence = createDto.ToEntity();
            if (residence == null)
            {
                _logger.LogError("Failed to map CreateMasterResidenceDto to entity");
                throw new InvalidOperationException("Failed to map DTO to entity");
            }

            // Create in repository
            var createdResidence = await _repository.CreateAsync(residence);

            if (createdResidence == null)
            {
                _logger.LogError("Repository returned null after creating residence");
                throw new InvalidOperationException("Failed to create residence in database");
            }

            var responseDto = createdResidence.ToResponseDto();
            _logger.LogInformation($"Successfully created residence with ID '{responseDto.Id}'");
            return responseDto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating residence");
            throw;
        }
    }

    /// <summary>
    /// Update residence with partial update and validation
    /// </summary>
    public async Task<MasterResidenceResponseDto?> UpdateResidenceAsync(string id, UpdateMasterResidenceDto updateDto)
    {
        try
        {
            // Validate ID
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger.LogWarning("UpdateResidenceAsync called with null or empty ID");
                throw new ArgumentException("ID cannot be null or empty", nameof(id));
            }

            // Validate DTO
            if (updateDto == null)
            {
                _logger.LogWarning("UpdateResidenceAsync called with null DTO");
                throw new ArgumentNullException(nameof(updateDto), "Update DTO cannot be null");
            }

            // Business logic validation
            if (string.IsNullOrWhiteSpace(updateDto.ResidenceTh) &&
                string.IsNullOrWhiteSpace(updateDto.ResidenceEng))
            {
                // If both are being updated and both are empty, this is invalid
                if ((updateDto.ResidenceTh != null || updateDto.ResidenceEng != null) &&
                    string.IsNullOrWhiteSpace(updateDto.ResidenceTh) &&
                    string.IsNullOrWhiteSpace(updateDto.ResidenceEng))
                {
                    _logger.LogWarning("UpdateResidenceAsync: Attempting to set both names to empty");
                    throw new ArgumentException("Either ResidenceTh or ResidenceEng must be provided");
                }
            }

            if (updateDto.PostalCode.HasValue && (updateDto.PostalCode < 0 || updateDto.PostalCode > 999999))
            {
                _logger.LogWarning($"UpdateResidenceAsync: Invalid postal code {updateDto.PostalCode}");
                throw new ArgumentException("PostalCode must be between 0 and 999999");
            }

            // Get existing residence
            var existingResidence = await _repository.GetByIdAsync(id);

            if (existingResidence == null)
            {
                _logger.LogWarning($"UpdateResidenceAsync: Residence with ID '{id}' not found");
                return null;
            }

            // Apply partial update
            existingResidence.UpdateFromDto(updateDto);

            // Update in repository
            var result = await _repository.UpdateAsync(existingResidence);

            if (!result)
            {
                _logger.LogError($"Repository failed to update residence with ID '{id}'");
                throw new InvalidOperationException("Failed to save changes to database");
            }

            var responseDto = existingResidence.ToResponseDto();
            _logger.LogInformation($"Successfully updated residence with ID '{id}'");
            return responseDto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occurred while updating residence with ID '{id}'");
            throw;
        }
    }

    /// <summary>
    /// Delete residence with validation
    /// </summary>
    public async Task<bool> DeleteResidenceAsync(string id)
    {
        try
        {
            // Validate ID
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger.LogWarning("DeleteResidenceAsync called with null or empty ID");
                throw new ArgumentException("ID cannot be null or empty", nameof(id));
            }

            // Verify residence exists before deletion
            var existingResidence = await _repository.GetByIdAsync(id);
            if (existingResidence == null)
            {
                _logger.LogWarning($"DeleteResidenceAsync: Residence with ID '{id}' not found");
                return false;
            }

            // Delete from repository
            var result = await _repository.DeleteAsync(id);

            if (!result)
            {
                _logger.LogError($"Repository failed to delete residence with ID '{id}'");
                return false;
            }

            _logger.LogInformation($"Successfully deleted residence with ID '{id}'");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occurred while deleting residence with ID '{id}'");
            throw;
        }
    }
}
