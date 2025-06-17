using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tenderr.Application.UserManagement.Auth;
using Tenderr.Application.UserManagement.RegisterUser;

namespace Tenderr.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiVersion("1")]
public class AuthController(IMediator mediator) : ControllerBase
{

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterUserCommand command)
    {
        // MediatR handles dispatching the command to the appropriate handler
        var result = await mediator.Send(command);

        if (!result.IsSuccess)
        {
            // Return bad request with the error message
            return BadRequest(new { message = result.Message });
        }

        // Return success response with tokens
        return Ok(new
        {
            message = result.Message,
            userId = result.UserId,
            accessToken = result.AccessToken,
            refreshToken = result.RefreshToken,
            tokenExpiry = result.TokenExpiry
        });
    }
}
