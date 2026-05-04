using Microsoft.AspNetCore.Mvc;
using APIService.Repository.Interface;
using APIService.Entities;

namespace APIService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MasterResidenceController : ControllerBase
    {
        private readonly IMasterResidenceRepository _repository;

        public MasterResidenceController(IMasterResidenceRepository repository)
        {
            _repository = repository;
        }

        // GET: api/masterresidence
        [HttpGet]
        public async Task<IActionResult> GetMasterResidences()
        {
            var residences = await _repository.GetAllAsync();
            return Ok(residences);
        }

        // GET: api/masterresidence/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMasterResidence(string id)
        {
            var residence = await _repository.GetByIdAsync(id);

            if (residence == null)
            {
                return NotFound();
            }

            return Ok(residence);
        }

        // POST: api/masterresidence
        [HttpPost]
        public async Task<IActionResult> CreateMasterResidence([FromBody] MasterResidence residence)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdResidence = await _repository.CreateAsync(residence);
            return CreatedAtAction(nameof(GetMasterResidence), new { id = createdResidence.Id }, createdResidence);
        }

        // PUT: api/masterresidence/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMasterResidence(string id, [FromBody] MasterResidence residence)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingResidence = await _repository.GetByIdAsync(id);
            if (existingResidence == null)
                return NotFound();

            residence.Id = id;
            var result = await _repository.UpdateAsync(residence);
            return Ok(new { message = "Updated successfully", success = result });
        }

        // DELETE: api/masterresidence/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMasterResidence(string id)
        {
            var result = await _repository.DeleteAsync(id);
            if (!result)
                return NotFound();

            return Ok(new { message = "Deleted successfully", success = result });
        }
    }
}