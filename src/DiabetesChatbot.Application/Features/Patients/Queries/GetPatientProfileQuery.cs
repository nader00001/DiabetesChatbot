using DiabetesChatbot.Application.Common.Interfaces;
using MediatR;

namespace DiabetesChatbot.Application.Features.Patients.Queries;

public sealed record PatientProfileDto(
    Guid Id,
    string Telephone,
    string? Email,
    string Sexe,
    string TypeDiabete,
    int? Age,
    DateTime? DateDiagnostic,
    decimal? Poids,
    decimal? Taille,
    string Role,
    DateTime CreatedAt);

public sealed record GetPatientProfileQuery(Guid PatientId) : IRequest<PatientProfileDto?>;

public sealed class GetPatientProfileQueryHandler(IPatientRepository patients)
    : IRequestHandler<GetPatientProfileQuery, PatientProfileDto?>
{
    public async Task<PatientProfileDto?> Handle(GetPatientProfileQuery request, CancellationToken cancellationToken)
    {
        var patient = await patients.GetByIdAsync(request.PatientId, cancellationToken);
        if (patient is null) return null;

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
