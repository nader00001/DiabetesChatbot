using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Domain.Enums;

namespace DiabetesChatbot.UnitTests;

internal static class TestData
{
    public static Patient Patient(string telephone = "+21620000000") =>
        new(telephone, "hash", "homme", DiabetesType.Type1, age: 30);
}

internal sealed class InMemoryPatientRepository : IPatientRepository
{
    public List<Patient> Items { get; } = [];
    public int SaveCount { get; private set; }

    public Task<Patient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(p => p.Id == id));

    public Task<Patient?> GetByTelephoneAsync(string telephone, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(p => p.Telephone == telephone));

    public Task<IReadOnlyList<Patient>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Patient>>(Items);

    public Task AddAsync(Patient patient, CancellationToken cancellationToken = default)
    {
        Items.Add(patient);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}

internal sealed class InMemoryConversationRepository : IConversationRepository
{
    public List<Conversation> Items { get; } = [];

    public Task<Conversation?> GetByIdAsync(Guid id, Guid patientId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(c => c.Id == id && c.PatientId == patientId));

    public Task<IReadOnlyList<Conversation>> GetHistoryAsync(Guid patientId, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Conversation>>(Items.Where(c => c.PatientId == patientId).ToList());

    public Task AddAsync(Conversation conversation, CancellationToken cancellationToken = default)
    {
        Items.Add(conversation);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}

internal sealed class StubAiChatService(AiChatResult result) : IAiChatService
{
    public string? LastQuestion { get; private set; }

    public Task<AiChatResult> GenerateResponseAsync(string question, Patient patient, CancellationToken cancellationToken = default)
    {
        LastQuestion = question;
        return Task.FromResult(result);
    }
}

internal sealed class FakeJwtTokenService : IJwtTokenService
{
    public string CreateToken(Patient patient) => $"token-{patient.Id}";
}
