using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Common;

namespace OrderManagement.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult HandleResult<T>(Result<T> result)
    {
        if (result == null) return NotFound();
        if (result.Success && result.Data != null) return Ok(result.Data);
        if (result.Success && result.Data == null) return NoContent();

        return BadRequest(result.Error);
    }
}