using ApiPracticWork.Services.DTO;
using ApiPracticWork.Services_Layer.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPracticWork.Controller;

[ApiController]
[Route("api/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<List<ProductDTO>>> GetAllV1([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalCount) = await productService.GetAllAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items);
    }

    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<ProductsResponseV2DTO>> GetAllV2([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var response = await productService.GetAllV2Async(page, pageSize);
        Response.Headers["X-Total-Count"] = response.Pagination.TotalCount.ToString();
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<ProductDTO>> GetByIdV1(int id)
    {
        var product = await productService.GetByIdAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet("{id:int}")]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<ProductV2DTO>> GetByIdV2(int id)
    {
        var product = await productService.GetByIdV2Async(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<ProductDTO>> Create([FromBody] CreateProductDTO dto)
    {
        var created = await productService.CreateAsync(dto);
        var version = HttpContext.Features.Get<IApiVersioningFeature>()?.RequestedApiVersion?.ToString() ?? "1.0";
        return Created($"/api/Products/{created.Id}?api-version={version}", created);
    }

    [HttpPut("{id:int}")]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDTO dto)
    {
        var success = await productService.UpdateAsync(id, dto);
        return success ? NoContent() : NotFound();
    }

    [HttpPatch("{id:int}")]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchProductDTO dto)
    {
        var success = await productService.PatchAsync(id, dto);
        return success ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await productService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }
}