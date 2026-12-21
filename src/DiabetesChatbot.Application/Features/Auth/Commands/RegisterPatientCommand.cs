using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Application.Common.Models;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Domain.Enums;
using MediatR;

namespace DiabetesChatbot.Application.Features.Auth.Commands;

public sealed record RegisterPatientCommand(
    string Telephone,
    string Password,
    string Sexe,
    DiabetesType TypeDiabete,
    int? Age = null,
    DateTime? DateDiagnostic = null,
    decimal? Poids = null,
    decimal? Taille = null) : IRequest<AuthResult?>;

public sealed class RegisterPatientCommandHandler(
    IPatientRepository patients,
    IPasswordService passwords,
    IJwtTokenService jwt) : IRequestHandler<RegisterPatientCommand, AuthResult?>
{
    public async Task<AuthResult?> Handle(RegisterPatientCommand request, CancellationToken cancellationToken)
    {
        var telephone = request.Telephone.Trim();
        if (await patients.GetByTelephoneAsync(telephone, cancellationToken) is not null)
            return null;

        var patient = new Patient(
            telephone,
            passwords.Hash(request.Password),
            request.Sexe.Trim(),
            request.TypeDiabete,
            request.Age,
            request.DateDiagnostic,
            request.Poids,
            request.Taille);

        await patients.AddAsync(patient, cancellationToken);
        await patients.SaveChangesAsync(cancellationToken);

        return new AuthResult(
            patient.Id,
            patient.Telephone,
            patient.TypeDiabete.ToString().ToLowerInvariant(),
            patient.Role.ToString().ToLowerInvariant(),
            jwt.CreateToken(patient));
    }
}
