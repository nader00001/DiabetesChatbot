using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Application.Features.Patients.Queries;
using DiabetesChatbot.Domain.Enums;
using MediatR;

namespace DiabetesChatbot.Application.Features.Patients.Commands;

public sealed record UpdatePatientProfileCommand(
    Guid PatientId,
    int? Age,
    string? Sexe,
    DiabetesType? TypeDiabete,
    DateTime? DateDiagnostic,
    decimal? Poids,
    decimal? Taille) : IRequest<PatientProfileDto?>;

public sealed class UpdatePatientProfileCommandHandler(IPatientRepository patients)
    : IRequestHandler<UpdatePatientProfileCommand, PatientProfileDto?>
{
    public async Task<PatientProfileDto?> Handle(UpdatePatientProfileCommand request, CancellationToken cancellationToken)
    {
        var patient = await patients.GetByIdAsync(request.PatientId, cancellationToken);
        if (patient is null) return null;

        patient.UpdateProfile(
            request.Age,
            request.Sexe,
            request.TypeDiabete,
            request.DateDiagnostic,
            request.Poids,
            request.Taille);

        await patients.SaveChangesAsync(cancellationToken);

        return new PatientProfileDto(
            patient.Id,
            patient.Telephone,
            patient.Email,
            patient.Sexe,
            patient.TypeDiabete.ToString().ToLowerInvariant(),
            patient.Age,
            patient.DateDiagnostic,
            patient.Poids,
            patient.Taille,
            patient.Role.ToString().ToLowerInvariant(),
            patient.CreatedAt);
    }
}
