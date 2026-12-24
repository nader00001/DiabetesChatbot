using DiabetesChatbot.Api.Extensions;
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
public class ChatController(ISender sender) : ControllerBase
{
    /// <summary>Pose une question à l'assistant. Sans <c>sessionId</c>, une nouvelle conversation est créée.</summary>
    [HttpPost]
    [ProducesResponseType<ChatResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ChatResult>> Send(ChatRequest request, CancellationToken cancellationToken) =>
        await sender.Send(new SendMessageCommand(User.GetPatientId(), request.Question, request.SessionId), cancellationToken);

    /// <summary>Renvoie les conversations du patient connecté, de la plus récente à la plus ancienne.</summary>
    [HttpGet("history")]
    [ProducesResponseType<IReadOnlyList<ConversationDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ConversationDto>>> GetHistory(CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetConversationHistoryQuery(User.GetPatientId()), cancellationToken));
}

public record ChatRequest(string Question, Guid? SessionId = null);
