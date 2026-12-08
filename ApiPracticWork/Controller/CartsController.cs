using Microsoft.AspNetCore.Authorization;

namespace ApiPracticWork.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartsController(ICartService cartService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CartDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalCount) = await cartService.GetAllAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CartDTO>> GetById(int id)
    {
        var cart = await cartService.GetByIdAsync(id);

        if (cart is null)
            return NotFound();

        return Ok(cart);
    }

    [HttpPost]
    public async Task<ActionResult<CartDTO>> Create([FromBody] CreateCartDTO dto)
    {
        var created = await cartService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCartDTO dto)
    {
        var success = await cartService.UpdateAsync(id, dto);

        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchCartDTO dto)
    {
        var success = await cartService.PatchAsync(id, dto);

        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await cartService.DeleteAsync(id);

        if (!success)
            return NotFound();

        return NoContent();
    }
}