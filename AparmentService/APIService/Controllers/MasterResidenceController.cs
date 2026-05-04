using Microsoft.AspNetCore.Mvc;
using APIService.Entities;
using Microsoft.EntityFrameworkCore;

namespace APIService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MasterResidenceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MasterResidenceController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/masterresidence
        [HttpGet]
        public async Task<IActionResult> GetMasterResidences()
        {
            var residences = await _context.MasterResidences.ToListAsync();
            return Ok(residences);
        }

        // GET: api/masterresidence/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMasterResidence(string id)
        {
            var residence = await _context.MasterResidences.FindAsync(id);

            if (residence == null)
            {
                return NotFound();
            }

            return Ok(residence);
        }
    }
}