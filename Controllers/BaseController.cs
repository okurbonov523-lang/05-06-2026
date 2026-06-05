using Infrastructure.Results;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;


public abstract class BaseController : ControllerBase
{
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Data);

        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(new { error = result.Error }),
            ErrorType.Validation => BadRequest(new { error = result.Error }),
            ErrorType.Conflict => Conflict(new { error = result.Error }),
            _ => StatusCode(500, new { error = "An unexpected error occurred." })
        };
    }
}