using DiabetesChatbot.Application.Features.Patients.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiabetesChatbot.Api.Controllers;

[ApiController]
[Route("api/patients")]
[Authorize(Roles = "Admin,Doctor")]
[Produces("application/json")]
public sealed class PatientsController(ISender sender) : ControllerBase
{
    /// <summary>Lists all patients (medical staff only).</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PatientListItem>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<PatientListItem>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetPatientsQuery(), cancellationToken));
}
