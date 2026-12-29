using Microsoft.AspNetCore.Mvc;
// vipul
namespace ProductAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductsController(IProductService service) => _service = service;

        [HttpGet("GetAllProducts", Name ="GetAllProducts")]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());


        [HttpGet("search")]
        public async Task<IActionResult> Search(
    [FromQuery] string? name,
    [FromQuery] string? category)
        {
            var products = await _service.SearchAsync(name, category);

            if (!products.Any())
                return NotFound("No products found.");

            return Ok(products);
        }


        [HttpGet("{id}" , Name ="GetProductById")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);
            return product == null ? NotFound() : Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
        {
            var res = await _service.CreateAsync(dto);
            if (res.StatusCode == 409) return Conflict(new { message = res.Error });
            return CreatedAtAction(nameof(GetById), new { id = res.Product!.Id }, res.Product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDto dto) =>
            await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) =>
            await _service.DeleteAsync(id) ? NoContent() : NotFound();

        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 5) =>
            Ok(await _service.GetLowStockAsync(threshold));
    }
}