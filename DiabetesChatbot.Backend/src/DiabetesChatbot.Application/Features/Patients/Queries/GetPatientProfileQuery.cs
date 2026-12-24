using DiabetesChatbot.Application.Common.Exceptions;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using MediatR;

namespace DiabetesChatbot.Application.Features.Patients.Queries;

public record GetPatientProfileQuery(Guid PatientId) : IRequest<PatientProfileDto>;

public record PatientProfileDto(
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
    DateTime CreatedAt)
{
    public static PatientProfileDto FromPatient(Patient patient) => new(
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

public class GetPatientProfileQueryHandler(IPatientRepository patients)
    : IRequestHandler<GetPatientProfileQuery, PatientProfileDto>
{
    public async Task<PatientProfileDto> Handle(GetPatientProfileQuery request, CancellationToken cancellationToken)
    {
        var patient = await patients.GetByIdAsync(request.PatientId, cancellationToken)
            ?? throw new NotFoundException("Patient", request.PatientId);

        return PatientProfileDto.FromPatient(patient);
    }
}
