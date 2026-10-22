using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DiabetesChatbot.Infrastructure.Repositories;

public sealed class PatientRepository(AppDbContext db) : IPatientRepository
{
    public Task<Patient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Patients.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Patient?> GetByTelephoneAsync(string telephone, CancellationToken cancellationToken = default) =>
        db.Patients.FirstOrDefaultAsync(x => x.Telephone == telephone, cancellationToken);

    public async Task<IReadOnlyList<Patient>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Patients.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public Task AddAsync(Patient patient, CancellationToken cancellationToken = default) => db.Patients.AddAsync(patient, cancellationToken).AsTask();
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}
