using Microsoft.AspNetCore.Mvc;

namespace Tenderr.Api;

[ApiController]
[Route("api/v1/[controller]")]
public abstract class BaseController : ControllerBase
{
    // Common functionality for all controllers can be added here
    // For example, a method to return standardized API responses

    protected IActionResult ApiResponse<T>(T data, string? message = null) => Ok(new
    {
        Success = true,
        Message = message,
        Data = data
    });

    protected IActionResult ApiError(string message, int statusCode = 400) => StatusCode(statusCode, new
    {
        Success = false,
        Message = message
    });
}