using Microsoft.AspNetCore.Mvc;
using APIService.Repository.Interface;
using APIService.Entities;
using APIService.Models;
using APIService.Helpers;

namespace APIService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MasterResidenceController : ControllerBase
    {
        private readonly IMasterResidenceRepository _repository;

        public MasterResidenceController(IMasterResidenceRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // GET: api/masterresidence
        [HttpGet]
        public async Task<IActionResult> GetMasterResidences()
        {
            try
            {
                var residences = await _repository.GetAllAsync();
                
                if (residences == null)
                    return Ok(new List<MasterResidenceResponseDto>());

                var responseDtos = residences
                    .Select(r => r?.ToResponseDto())
                    .Where(r => r != null)
                    .ToList();

                return Ok(responseDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // GET: api/masterresidence/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMasterResidence(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { message = "ID cannot be null or empty" });

            try
            {
                var residence = await _repository.GetByIdAsync(id);

                if (residence == null)
                    return NotFound(new { message = $"Residence with ID '{id}' not found" });

                var responseDto = residence.ToResponseDto();
                return Ok(responseDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // POST: api/masterresidence
        [HttpPost]
        public async Task<IActionResult> CreateMasterResidence([FromBody] CreateMasterResidenceDto createDto)
        {
            if (createDto == null)
                return BadRequest(new { message = "Request body cannot be null" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Map DTO to entity
                var residence = createDto.ToEntity();
                
                if (residence == null)
                    return BadRequest(new { message = "Failed to map DTO to entity" });

                var createdResidence = await _repository.CreateAsync(residence);
                
                if (createdResidence == null)
                    return StatusCode(500, new { message = "Failed to create residence" });

                var responseDto = createdResidence.ToResponseDto();
                return CreatedAtAction(nameof(GetMasterResidence), new { id = responseDto.Id }, responseDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // PUT: api/masterresidence/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMasterResidence(string id, [FromBody] UpdateMasterResidenceDto updateDto)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { message = "ID cannot be null or empty" });

            if (updateDto == null)
                return BadRequest(new { message = "Request body cannot be null" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Get existing residence
                var existingResidence = await _repository.GetByIdAsync(id);
                
                if (existingResidence == null)
                    return NotFound(new { message = $"Residence with ID '{id}' not found" });

                // Apply partial update
                existingResidence.UpdateFromDto(updateDto);
                
                if (existingResidence == null)
                    return BadRequest(new { message = "Failed to update residence" });

                var result = await _repository.UpdateAsync(existingResidence);
                
                if (!result)
                    return StatusCode(500, new { message = "Failed to save changes to database" });

                var responseDto = existingResidence.ToResponseDto();
                return Ok(new { message = "Updated successfully", success = result, data = responseDto });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // DELETE: api/masterresidence/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMasterResidence(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { message = "ID cannot be null or empty" });

            try
            {
                // Verify residence exists before deletion
                var existingResidence = await _repository.GetByIdAsync(id);
                if (existingResidence == null)
                    return NotFound(new { message = $"Residence with ID '{id}' not found" });

                var result = await _repository.DeleteAsync(id);
                
                if (!result)
                    return StatusCode(500, new { message = "Failed to delete residence" });

                return Ok(new { message = "Deleted successfully", success = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }
}