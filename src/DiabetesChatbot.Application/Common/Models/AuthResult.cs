using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Application.Common.Models;

public sealed record AuthResult(
    Guid PatientId,
    string Telephone,
    string TypeDiabete,
    string Role,
    string Token);

internal static class AuthResultFactory
{
    public static AuthResult Create(Patient patient, string token) => new(
        patient.Id,
        patient.Telephone,
        patient.TypeDiabete.ToString().ToLowerInvariant(),
        patient.Role.ToString().ToLowerInvariant(),
        token);
}
