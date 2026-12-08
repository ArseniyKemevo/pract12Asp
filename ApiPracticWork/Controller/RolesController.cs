using Microsoft.AspNetCore.Authorization;

namespace ApiPracticWork.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class RolesController(IRoleService roleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RoleDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalCount) = await roleService.GetAllAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoleDTO>> GetById(int id)
    {
        var role = await roleService.GetByIdAsync(id);

        if (role is null)
            return NotFound();

        return Ok(role);
    }

    [HttpPost]
    public async Task<ActionResult<RoleDTO>> Create([FromBody] CreateRoleDTO dto)
    {
        var created = await roleService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleDTO dto)
    {
        var success = await roleService.UpdateAsync(id, dto);

        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchRoleDTO dto)
    {
        var success = await roleService.PatchAsync(id, dto);

        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await roleService.DeleteAsync(id);

        if (!success)
            return NotFound();

        return NoContent();
    }
}