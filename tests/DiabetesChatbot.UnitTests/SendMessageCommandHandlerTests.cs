using DiabetesChatbot.Application.Common.Exceptions;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Application.Features.Chat.Commands;
using DiabetesChatbot.Domain.Enums;

namespace DiabetesChatbot.UnitTests;

public sealed class SendMessageCommandHandlerTests
{
    private readonly InMemoryPatientRepository _patients = new();
    private readonly InMemoryConversationRepository _conversations = new();

    private SendMessageCommandHandler CreateHandler(AiChatResult aiResult) =>
        new(_patients, _conversations, new StubAiChatService(aiResult));

    [Fact]
    public async Task New_question_creates_a_conversation_with_user_and_bot_messages()
    {
        var patient = TestData.Patient();
        _patients.Items.Add(patient);
        var handler = CreateHandler(new AiChatResult("Mangez équilibré.", "nutrition", 0.9, false, ["Google Gemini"]));

        var result = await handler.Handle(new SendMessageCommand(patient.Id, "Que manger le soir ?", null), CancellationToken.None);

        var conversation = Assert.Single(_conversations.Items);
        Assert.Equal(conversation.Id, result.SessionId);
        Assert.Equal(new[] { MessageRole.User, MessageRole.Bot }, conversation.Messages.Select(m => m.Role));
        Assert.Equal(new[] { "nutrition", "style_vie" }, result.Categories);
        Assert.False(result.Emergency);
    }

    [Fact]
    public async Task Existing_session_is_reused()
    {
        var patient = TestData.Patient();
        _patients.Items.Add(patient);
        var handler = CreateHandler(new AiChatResult("Ok", "general", 0.8, false, []));

        var first = await handler.Handle(new SendMessageCommand(patient.Id, "Bonjour", null), CancellationToken.None);
        var second = await handler.Handle(new SendMessageCommand(patient.Id, "Et ensuite ?", first.SessionId), CancellationToken.None);

        Assert.Equal(first.SessionId, second.SessionId);
        Assert.Equal(4, Assert.Single(_conversations.Items).Messages.Count);
    }

    [Fact]
    public async Task Emergency_symptoms_are_flagged_even_when_the_model_misses_them()
    {
        var patient = TestData.Patient();
        _patients.Items.Add(patient);
        var handler = CreateHandler(new AiChatResult("Buvez de l'eau.", "general", 0.6, false, []));

        var result = await handler.Handle(
            new SendMessageCommand(patient.Id, "Ma glycémie est à 0,45 g/l et je tremble", null), CancellationToken.None);

        Assert.True(result.Emergency);
        Assert.Equal("urgence", result.Intention);
        Assert.StartsWith(SendMessageCommandHandler.EmergencyAdvice, result.Reponse);
    }

    [Fact]
    public async Task Unknown_patient_throws_not_found()
    {
        var handler = CreateHandler(new AiChatResult("Ok", "general", 1, false, []));

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new SendMessageCommand(Guid.NewGuid(), "Bonjour", null), CancellationToken.None));
    }
}
