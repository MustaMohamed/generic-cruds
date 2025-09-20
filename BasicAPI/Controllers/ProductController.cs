using BasicAPI.Core;
using BasicAPI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BasicAPI.Controllers;

[ApiController]
[Route("api/[controller]s")]
public class ProductController(IBaseService<Product> service) : BaseController<Product>(service)
{
    private readonly IBaseService<Product> _service = service;

    public override async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        var entities = await _service.GetAsync(null, null, p => p.Category!);
        return Ok(entities);
    }
}