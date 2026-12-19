using DiabetesChatbot.Application.Common.Models;
using DiabetesChatbot.Application.Features.Auth.Commands;
using DiabetesChatbot.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiabetesChatbot.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
[Produces("application/json")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    /// <summary>Creates a patient account and returns a JWT.</summary>
    [HttpPost("register")]
    [ProducesResponseType<AuthResult>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResult>> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RegisterPatientCommand(
            request.Telephone, request.Password, request.Sexe, request.TypeDiabete,
            request.Age, request.DateDiagnostic, request.Poids, request.Taille), cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Authenticates a patient with phone number and password.</summary>
    [HttpPost("login")]
    [ProducesResponseType<AuthResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResult>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginCommand(request.Telephone, request.Password), cancellationToken);
        return result is null
            ? Unauthorized(new { message = "Téléphone ou mot de passe incorrect" })
            : Ok(result);
    }
}

public sealed record LoginRequest(string Telephone, string Password);

public sealed record RegisterRequest(
    string Telephone,
    string Password,
    string Sexe,
    DiabetesType TypeDiabete,
    int? Age = null,
    DateTime? DateDiagnostic = null,
    decimal? Poids = null,
    decimal? Taille = null);
