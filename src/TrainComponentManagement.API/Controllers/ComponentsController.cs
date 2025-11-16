using Microsoft.AspNetCore.Mvc;
using TrainComponentManagement.Application.DTOs;
using TrainComponentManagement.Application.Services;

namespace TrainComponentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ComponentsController : ControllerBase
{
    private readonly IComponentService _service;
    private readonly ILogger<ComponentsController> _logger;

    public ComponentsController(
        IComponentService service,
        ILogger<ComponentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated list of components
    /// </summary>
    /// <param name="pageNumber">Page number (default: 0, zero-indexed)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <param name="searchTerm">Optional search term</param>
    /// <returns>Paginated list of components</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ComponentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ComponentDto>>> GetPaged(
        [FromQuery] int pageNumber = 0,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? searchTerm = null)
    {
        var result = await _service.GetPagedAsync(pageNumber, pageSize, searchTerm);
        return Ok(result);
    }

    /// <summary>
    /// Create a new component
    /// </summary>
    /// <param name="dto">Component data</param>
    /// <returns>Created component</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ComponentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ComponentDto>> Create([FromBody] CreateComponentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var component = await _service.CreateAsync(dto);
        return Created($"/api/components/{component.Id}", component);
    }

    /// <summary>
    /// Update an existing component
    /// </summary>
    /// <param name="id">Component ID</param>
    /// <param name="dto">Updated component data</param>
    /// <returns>Updated component</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ComponentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComponentDto>> Update(int id, [FromBody] UpdateComponentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var component = await _service.UpdateAsync(id, dto);
        return Ok(component);
    }

    /// <summary>
    /// Assign quantity to a component
    /// </summary>
    /// <param name="id">Component ID</param>
    /// <param name="dto">Quantity data</param>
    /// <returns>No content</returns>
    [HttpPost("{id}/quantity")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignQuantity(int id, [FromBody] AssignQuantityDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        await _service.AssignQuantityAsync(id, dto.Quantity);
        return NoContent();
    }

    /// <summary>
    /// Delete a component
    /// </summary>
    /// <param name="id">Component ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}


