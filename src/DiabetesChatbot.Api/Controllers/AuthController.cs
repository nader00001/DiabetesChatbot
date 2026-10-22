using DiabetesChatbot.Application.Features.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiabetesChatbot.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginCommand(request.Telephone, request.Password), cancellationToken);
        return result is null ? Unauthorized(new { message = "Téléphone ou mot de passe incorrect" }) : Ok(result);
    }
}

public sealed record LoginRequest(string Telephone, string Password);
