using Microsoft.AspNetCore.Authorization;

namespace ApiPracticWork.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class UserRolesController(IUserRoleService userRoleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<UserRoleDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalCount) = await userRoleService.GetAllAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserRoleDTO>> GetById(int id)
    {
        var userRole = await userRoleService.GetByIdAsync(id);

        if (userRole is null)
            return NotFound();

        return Ok(userRole);
    }

    [HttpPost]
    public async Task<ActionResult<UserRoleDTO>> Create([FromBody] CreateUserRoleDTO dto)
    {
        var created = await userRoleService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRoleDTO dto)
    {
        var success = await userRoleService.UpdateAsync(id, dto);

        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchUserRoleDTO dto)
    {
        var success = await userRoleService.PatchAsync(id, dto);

        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await userRoleService.DeleteAsync(id);

        if (!success)
            return NotFound();

        return NoContent();
    }
}