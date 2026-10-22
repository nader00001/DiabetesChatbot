namespace DiabetesChatbot.Application.Common.Models;

public sealed record AuthResult(
    Guid PatientId,
    string Telephone,
    string TypeDiabete,
    string Role,
    string Token);
