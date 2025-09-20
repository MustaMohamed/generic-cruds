using Microsoft.AspNetCore.Mvc;

namespace BasicAPI.Core;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController<T>(IBaseService<T> service) : ControllerBase
    where T : class, IBaseEntity
{
    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<T>>> GetAll()
    {
        var entities = await service.GetAsync();
        return Ok(entities);
    }

    [HttpGet("{id}")]
    public virtual async Task<ActionResult<T>> GetById(int id)
    {
        var entity = await service.GetByIdAsync(id);

        if (entity == null)
        {
            return NotFound();
        }

        return Ok(entity);
    }

    [HttpPost]
    public virtual async Task<ActionResult<T>> Post(T entity)
    {
        var createdEntity = await service.CreateAsync(entity);
        // Returns a 201 Created status with a link to the new resource
        return CreatedAtAction(nameof(GetById), new { id = createdEntity.Id }, createdEntity);
    }

    [HttpPut("{id}")]
    public virtual async Task<IActionResult> Put(int id, T entity)
    {
        var success = await service.UpdateAsync(id, entity);

        if (!success)
        {
            return NotFound();
        }

        return NoContent(); // 204 No Content is standard for a successful PUT
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(int id)
    {
        var success = await service.DeleteAsync(id);

        if (!success)
        {
            return NotFound();
        }

        return NoContent(); // 204 No Content is standard for a successful DELETE
    }
}