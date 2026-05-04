using Microsoft.AspNetCore.Mvc;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        // GET: api/product
        [HttpGet]
        public IActionResult Get()
        {
            var products = new List<string>
            {
                "iPhone",
                "Laptop",
                "Keyboard"
            };

            return Ok(products);
        }

        // GET: api/product/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok($"Product ID: {id}");
        }

        // POST: api/product
        [HttpPost]
        public IActionResult Create([FromBody] string name)
        {
            return Ok($"Created: {name}");
        }
    }
}