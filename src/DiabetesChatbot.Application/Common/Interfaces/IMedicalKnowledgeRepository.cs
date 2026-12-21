
using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Application.Common.Interfaces;

public interface IMedicalKnowledgeRepository
{
    Task<IReadOnlyList<MedicalKnowledge>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
