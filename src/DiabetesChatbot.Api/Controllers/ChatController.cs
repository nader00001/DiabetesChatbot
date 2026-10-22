using System.Security.Claims;
using DiabetesChatbot.Application.Features.Chat.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiabetesChatbot.Api.Controllers;

[ApiController]
[Route("api/chat")]
[Authorize]
public sealed class ChatController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ChatResult>> Send([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        var patientId = GetPatientId();
        var result = await sender.Send(new SendMessageCommand(patientId, request.Question, request.SessionId), cancellationToken);
        return Ok(result);
    }

    private Guid GetPatientId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(value ?? throw new UnauthorizedAccessException());
    }
}

public sealed record ChatRequest(string Question, Guid? SessionId = null);
