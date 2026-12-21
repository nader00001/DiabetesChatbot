using System.Security.Claims;
using DiabetesChatbot.Application.Features.Chat.Commands;
using DiabetesChatbot.Application.Features.Chat.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiabetesChatbot.Api.Controllers;

[ApiController]
[Route("api/chat")]
[Authorize]
[Produces("application/json")]
public sealed class ChatController(ISender sender) : ControllerBase
{
    /// <summary>Sends a question to the assistant. Omit <c>sessionId</c> to start a new conversation.</summary>
    [HttpPost]
    [ProducesResponseType<ChatResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ChatResult>> Send([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new SendMessageCommand(GetPatientId(), request.Question, request.SessionId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Returns the current patient's conversations, most recent first.</summary>
    [HttpGet("history")]
    [ProducesResponseType<IReadOnlyList<ConversationDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ConversationDto>>> History(CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetChatHistoryQuery(GetPatientId()), cancellationToken));

    private Guid GetPatientId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : throw new UnauthorizedAccessException("Jeton invalide.");
    }
}

public sealed record ChatRequest(string Question, Guid? SessionId = null);
