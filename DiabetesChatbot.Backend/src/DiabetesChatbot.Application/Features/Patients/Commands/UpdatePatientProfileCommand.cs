using DiabetesChatbot.Application.Common.Exceptions;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Application.Features.Patients.Queries;
using DiabetesChatbot.Domain.Enums;
using MediatR;

namespace DiabetesChatbot.Application.Features.Patients.Commands;

public record UpdatePatientProfileCommand(
    Guid PatientId,
    int? Age,
    string? Sexe,
    DiabetesType? TypeDiabete,
    DateTime? DateDiagnostic,
    decimal? Poids,
    decimal? Taille) : IRequest<PatientProfileDto>;

public class UpdatePatientProfileCommandHandler(IPatientRepository patients)
    : IRequestHandler<UpdatePatientProfileCommand, PatientProfileDto>
{
    public async Task<PatientProfileDto> Handle(UpdatePatientProfileCommand request, CancellationToken cancellationToken)
    {
        var patient = await patients.GetByIdAsync(request.PatientId, cancellationToken)
            ?? throw new NotFoundException("Patient", request.PatientId);

        patient.UpdateProfile(
            request.Age,
            request.Sexe,
            request.TypeDiabete,
            request.DateDiagnostic,
            request.Poids,
            request.Taille);

        await patients.SaveChangesAsync(cancellationToken);

        return PatientProfileDto.FromPatient(patient);
    }
}
