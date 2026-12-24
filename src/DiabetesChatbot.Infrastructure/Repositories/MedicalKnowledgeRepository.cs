using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DiabetesChatbot.Infrastructure.Repositories;

public class MedicalKnowledgeRepository(AppDbContext db) : IMedicalKnowledgeRepository
{
    public async Task<IReadOnlyList<MedicalKnowledge>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.MedicalKnowledge.AsNoTracking().OrderBy(x => x.Id).ToListAsync(cancellationToken);
}
