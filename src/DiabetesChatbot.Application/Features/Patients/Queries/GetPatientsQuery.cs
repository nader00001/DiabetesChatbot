using MediatR;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Enums;

namespace DiabetesChatbot.Application.Features.Patients.Queries;

public sealed record GetPatientsQuery : IRequest<IReadOnlyList<PatientListItem>>;

public sealed record PatientListItem(Guid Id, string Telephone, string Sexe, string TypeDiabete, string Role);

public sealed class GetPatientsQueryHandler(IPatientRepository patients) : IRequestHandler<GetPatientsQuery, IReadOnlyList<PatientListItem>>
{
    public async Task<IReadOnlyList<PatientListItem>> Handle(GetPatientsQuery request, CancellationToken cancellationToken)
    {
        var items = await patients.GetAllAsync(cancellationToken);
        return items.Select(p => new PatientListItem(
            p.Id, p.Telephone, p.Sexe, p.TypeDiabete.ToString().ToLowerInvariant(), p.Role.ToString().ToLowerInvariant())).ToList();
    }
}
