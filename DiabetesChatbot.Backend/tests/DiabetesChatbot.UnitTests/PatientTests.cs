using DiabetesChatbot.Application.Common.Exceptions;
using DiabetesChatbot.Application.Features.Chat.Queries;
using DiabetesChatbot.Application.Features.Patients.Commands;
using DiabetesChatbot.Application.Features.Patients.Validators;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Domain.Enums;

namespace DiabetesChatbot.UnitTests;

public class PatientTests
{
    private readonly InMemoryPatientRepository _patients = new();

    [Fact]
    public async Task Profile_update_is_saved_and_dates_are_utc()
    {
        var patient = TestData.Patient();
        _patients.Items.Add(patient);
        var handler = new UpdatePatientProfileCommandHandler(_patients);

        var profile = await handler.Handle(
            new UpdatePatientProfileCommand(patient.Id, 40, null, DiabetesType.Type2, new DateTime(2020, 1, 15), 80, 180),
            CancellationToken.None);

        Assert.Equal(1, _patients.SaveCount);
        Assert.Equal("type2", profile.TypeDiabete);
        Assert.Equal("homme", profile.Sexe);
        Assert.Equal(DateTimeKind.Utc, profile.DateDiagnostic!.Value.Kind);
    }

    [Fact]
    public async Task Updating_an_unknown_patient_throws_not_found()
    {
        var handler = new UpdatePatientProfileCommandHandler(_patients);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new UpdatePatientProfileCommand(Guid.NewGuid(), 40, null, null, null, null, null), CancellationToken.None));
    }

    [Theory]
    [InlineData(200, "homme")]
    [InlineData(40, "Non précisé")]
    public void Invalid_profile_is_rejected(int age, string sexe)
    {
        var command = new UpdatePatientProfileCommand(Guid.NewGuid(), age, sexe, null, null, null, null);

        Assert.False(new UpdatePatientProfileCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Optional_profile_fields_can_be_omitted()
    {
        var command = new UpdatePatientProfileCommand(Guid.NewGuid(), null, null, null, null, null, null);

        Assert.True(new UpdatePatientProfileCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public async Task History_uses_the_ids_and_roles_expected_by_the_frontend()
    {
        var conversations = new InMemoryConversationRepository();
        var conversation = new Conversation(Guid.NewGuid());
        conversation.AddMessage(new Message(conversation.Id, MessageRole.User, "Bonjour"));
        conversation.AddMessage(new Message(conversation.Id, MessageRole.Bot, "Bonjour !"));
        conversations.Items.Add(conversation);

        var history = await new GetConversationHistoryQueryHandler(conversations)
            .Handle(new GetConversationHistoryQuery(conversation.PatientId), CancellationToken.None);

        var dto = Assert.Single(history);
        Assert.Equal(conversation.Id, dto.Id);
        Assert.Equal(["USER", "BOT"], dto.Messages.Select(m => m.Role).Order().Reverse());
    }
}
