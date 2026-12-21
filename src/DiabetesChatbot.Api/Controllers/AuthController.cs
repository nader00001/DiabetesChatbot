using System.Security.Claims;
using DiabetesChatbot.Application.Features.Auth.Commands;
using DiabetesChatbot.Application.Features.Patients.Commands;
using DiabetesChatbot.Application.Features.Patients.Queries;
using DiabetesChatbot.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DiabetesChatbot.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterPatientRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new RegisterPatientCommand(
                request.Telephone,
                request.Password,
                request.Sexe,
                request.TypeDiabete,
                request.Age,
                request.DateDiagnostic,
                request.Poids,
                request.Taille),
            cancellationToken);

        return result is null
            ? Conflict(new { message = "Un patient avec ce téléphone existe déjà" })
            : CreatedAtAction(nameof(Register), result);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginCommand(request.Telephone, request.Password), cancellationToken);
        return result is null ? Unauthorized(new { message = "Téléphone ou mot de passe incorrect" }) : Ok(result);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var patientId = GetPatientId();
        var result = await sender.Send(new GetPatientProfileQuery(patientId), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var patientId = GetPatientId();
        var result = await sender.Send(new UpdatePatientProfileCommand(
            patientId,
            request.Age,
            request.Sexe,
            request.TypeDiabete,
            request.DateDiagnostic,
            request.Poids,
            request.Taille), cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    private Guid GetPatientId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(value ?? throw new UnauthorizedAccessException());
    }
}

public sealed class UpdateProfileRequest
{
    public string? Sexe { get; init; }
    public DiabetesType? TypeDiabete { get; init; }
    public int? Age { get; init; }
    public DateTime? DateDiagnostic { get; init; }
    public decimal? Poids { get; init; }
    public decimal? Taille { get; init; }
}

public sealed class RegisterPatientRequest
{
    [Required]
    public string Telephone { get; init; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; init; } = string.Empty;

    [Required]
    public string Sexe { get; init; } = string.Empty;

    public DiabetesType TypeDiabete { get; init; }

    [Range(0, 150)]
    public int? Age { get; init; }

    public DateTime? DateDiagnostic { get; init; }

    [Range(typeof(decimal), "0.01", "1000")]
    public decimal? Poids { get; init; }

    [Range(typeof(decimal), "0.01", "300")]
    public decimal? Taille { get; init; }
}

public sealed record LoginRequest(string Telephone, string Password);
