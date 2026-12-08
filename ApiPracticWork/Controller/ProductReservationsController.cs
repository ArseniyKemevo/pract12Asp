using ApiPracticWork.Services.DTO;
using ApiPracticWork.Services_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPracticWork.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductReservationsController(IProductReservationService reservationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductReservationDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalCount) = await reservationService.GetAllAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductReservationDTO>> GetById(int id)
    {
        var item = await reservationService.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("reserve")]
    public async Task<ActionResult<ProductReservationDTO>> Reserve([FromBody] CreateProductReservationDTO dto)
    {
        try
        {
            var created = await reservationService.ReserveProductAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var success = await reservationService.CancelReservationAsync(id);
        if (!success)
            return NotFound(new { error = $"Активное резервирование с Id={id} не найдено." });

        return NoContent();
    }
}