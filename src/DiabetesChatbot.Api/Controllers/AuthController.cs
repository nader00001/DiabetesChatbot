using DiabetesChatbot.Api.Extensions;
using DiabetesChatbot.Application.Common.Models;
using DiabetesChatbot.Application.Features.Auth.Commands;
using DiabetesChatbot.Application.Features.Patients.Commands;
using DiabetesChatbot.Application.Features.Patients.Queries;
using DiabetesChatbot.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiabetesChatbot.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController(ISender sender) : ControllerBase
{
    /// <summary>Crée un compte patient et renvoie un JWT.</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType<AuthResult>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResult>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterPatientCommand(
            request.Telephone,
            request.Password,
            request.Sexe,
            request.TypeDiabete,
            request.Age,
            request.DateDiagnostic,
            request.Poids,
            request.Taille);

        var result = await sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Connecte un patient avec son téléphone et son mot de passe.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<AuthResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResult>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginCommand(request.Telephone, request.Password), cancellationToken);
        if (result is null)
        {
            return Problem(
                title: "Non authentifié",
                detail: "Téléphone ou mot de passe incorrect.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return result;
    }

    /// <summary>Renvoie le profil du patient connecté.</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<PatientProfileDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PatientProfileDto>> GetProfile(CancellationToken cancellationToken) =>
        await sender.Send(new GetPatientProfileQuery(User.GetPatientId()), cancellationToken);

    /// <summary>Met à jour le profil médical du patient connecté.</summary>
    [Authorize]
    [HttpPut("me")]
    [ProducesResponseType<PatientProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PatientProfileDto>> UpdateProfile(UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdatePatientProfileCommand(
            User.GetPatientId(),
            request.Age,
            request.Sexe,
            request.TypeDiabete,
            request.DateDiagnostic,
            request.Poids,
            request.Taille);

        return await sender.Send(command, cancellationToken);
    }
}

public record LoginRequest(string Telephone, string Password);

public record RegisterRequest(
    string Telephone,
    string Password,
    string Sexe,
    DiabetesType TypeDiabete,
    int? Age = null,
    DateTime? DateDiagnostic = null,
    decimal? Poids = null,
    decimal? Taille = null);

public record UpdateProfileRequest(
    string? Sexe = null,
    DiabetesType? TypeDiabete = null,
    int? Age = null,
    DateTime? DateDiagnostic = null,
    decimal? Poids = null,
    decimal? Taille = null);
