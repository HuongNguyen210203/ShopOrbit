using Microsoft.AspNetCore.Mvc;
using ShopOrbit.Application.Common;
using ShopOrbit.Application.Products;

namespace ShopOrbit.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var query = new ProductQuery
        {
            Page = page,
            PageSize = pageSize,
            CategoryId = categoryId,
            Search = search
        };

        var result = await _service.GetPagedAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetProduct(Guid id, CancellationToken ct = default)
    {
        var product = await _service.GetByIdAsync(id, ct);
        if (product == null) return NotFound();
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(
        [FromBody] ProductDto input,
        CancellationToken ct = default)
    {
        var id = await _service.CreateAsync(input, ct);
        var created = await _service.GetByIdAsync(id, ct);

        return CreatedAtAction(nameof(GetProduct), new { id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProduct(
        Guid id,
        [FromBody] ProductDto input,
        CancellationToken ct = default)
    {
        var ok = await _service.UpdateAsync(id, input, ct);
        if (!ok) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken ct = default)
    {
        var ok = await _service.DeleteAsync(id, ct);
        if (!ok) return NotFound();
        return NoContent();
    }
}
