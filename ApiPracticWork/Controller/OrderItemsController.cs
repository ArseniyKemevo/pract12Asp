using Microsoft.AspNetCore.Authorization;

namespace ApiPracticWork.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderItemsController(IOrderItemService orderItemService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<OrderItemDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalCount) = await orderItemService.GetAllAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderItemDTO>> GetById(int id)
    {
        var item = await orderItemService.GetByIdAsync(id);

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<OrderItemDTO>> Create([FromBody] CreateOrderItemDTO dto)
    {
        var created = await orderItemService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderItemDTO dto)
    {
        var success = await orderItemService.UpdateAsync(id, dto);

        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchOrderItemDTO dto)
    {
        var success = await orderItemService.PatchAsync(id, dto);

        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await orderItemService.DeleteAsync(id);

        if (!success)
            return NotFound();

        return NoContent();
    }
}