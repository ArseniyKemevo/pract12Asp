using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace ApiPracticWork.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(
    IOrderService orderService,
    IAuthorizationService authorizationService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<List<OrderDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalCount) = await orderService.GetAllAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items);
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<OrderDTO>>> GetMyOrders()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var items = await orderService.GetByUserIdAsync(userId);
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDTO>> GetById(int id)
    {
        var order = await orderService.GetByIdAsync(id);
        if (order is null)
            return NotFound(new { error = $"Заказ с Id={id} не найден." });

        var authResult = await authorizationService.AuthorizeAsync(User, order, "OrderOwnerOrAdmin");
        if (!authResult.Succeeded)
            return Forbid();

        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDTO>> Create([FromBody] CreateOrderDTO dto)
    {
        var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var targetUserId = User.IsInRole("Admin") ? dto.UserId : currentUserId;

        var created = await orderService.CreateAsync(new CreateOrderDTO(targetUserId));
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDTO dto)
    {
        var order = await orderService.GetByIdAsync(id);
        if (order is null)
            return NotFound(new { error = $"Заказ с Id={id} не найден." });

        var authResult = await authorizationService.AuthorizeAsync(User, order, "OrderOwnerOrAdmin");
        if (!authResult.Succeeded)
            return Forbid();

        await orderService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchOrderDTO dto)
    {
        var order = await orderService.GetByIdAsync(id);
        if (order is null)
            return NotFound(new { error = $"Заказ с Id={id} не найден." });

        var authResult = await authorizationService.AuthorizeAsync(User, order, "OrderOwnerOrAdmin");
        if (!authResult.Succeeded)
            return Forbid();

        await orderService.PatchAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await orderService.GetByIdAsync(id);
        if (order is null)
            return NotFound(new { error = $"Заказ с Id={id} не найден." });

        var authResult = await authorizationService.AuthorizeAsync(User, order, "OrderOwnerOrAdmin");
        if (!authResult.Succeeded)
            return Forbid();

        await orderService.DeleteAsync(id);
        return NoContent();
    }
}