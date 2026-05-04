using Microsoft.AspNetCore.Mvc;
using APIService.Models;
using APIService.Service.Interface;

namespace APIService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MasterResidenceController : ControllerBase
    {
        private readonly IMasterResidenceService _service;
        private readonly ILogger<MasterResidenceController> _logger;

        public MasterResidenceController(
            IMasterResidenceService service,
            ILogger<MasterResidenceController> logger)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // GET: api/masterresidence
        [HttpGet]
        public async Task<IActionResult> GetMasterResidences()
        {
            try
            {
                var residences = await _service.GetAllResidencesAsync();
                return Ok(residences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all residences");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // GET: api/masterresidence/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMasterResidence(string id)
        {
            try
            {
                var residence = await _service.GetResidenceByIdAsync(id);

                if (residence == null)
                    return NotFound(new { message = $"Residence with ID '{id}' not found" });

                return Ok(residence);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, $"Validation error getting residence '{id}'");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting residence '{id}'");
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
                var createdResidence = await _service.CreateResidenceAsync(createDto);

                if (createdResidence == null)
                    return StatusCode(500, new { message = "Failed to create residence" });

                return CreatedAtAction(nameof(GetMasterResidence), new { id = createdResidence.Id }, createdResidence);
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogWarning(ex, "Null argument error creating residence");
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error creating residence");
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Operation error creating residence");
                return StatusCode(500, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating residence");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // PUT: api/masterresidence/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMasterResidence(string id, [FromBody] UpdateMasterResidenceDto updateDto)
        {
            if (updateDto == null)
                return BadRequest(new { message = "Request body cannot be null" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedResidence = await _service.UpdateResidenceAsync(id, updateDto);

                if (updatedResidence == null)
                    return NotFound(new { message = $"Residence with ID '{id}' not found" });

                return Ok(new { message = "Updated successfully", success = true, data = updatedResidence });
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogWarning(ex, $"Null argument error updating residence '{id}'");
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, $"Validation error updating residence '{id}'");
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, $"Operation error updating residence '{id}'");
                return StatusCode(500, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating residence '{id}'");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // DELETE: api/masterresidence/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMasterResidence(string id)
        {
            try
            {
                var result = await _service.DeleteResidenceAsync(id);

                if (!result)
                    return NotFound(new { message = $"Residence with ID '{id}' not found" });

                return Ok(new { message = "Deleted successfully", success = result });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, $"Validation error deleting residence '{id}'");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting residence '{id}'");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }
}