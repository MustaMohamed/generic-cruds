using BasicAPI.Core;
using BasicAPI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BasicAPI.Controllers;

[ApiController]
[Route("api/[controller]s")]
public class CategoryController(IBaseService<Category> service) : BaseController<Category>(service)
{
    public override async Task<ActionResult<IEnumerable<Category>>> GetAll()
    {
        var entities = await service.GetAsync(null, null, p => p.Products!);
        return Ok(entities);
    }
}