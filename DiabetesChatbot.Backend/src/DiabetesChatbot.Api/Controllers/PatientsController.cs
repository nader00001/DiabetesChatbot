using DiabetesChatbot.Application.Features.Patients.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiabetesChatbot.Api.Controllers;

[ApiController]
[Route("api/patients")]
[Authorize(Roles = "Admin,Doctor")]
[Produces("application/json")]
public class PatientsController(ISender sender) : ControllerBase
{
    /// <summary>Liste tous les patients (réservé au personnel médical).</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PatientListItem>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<PatientListItem>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetPatientsQuery(), cancellationToken));
}
