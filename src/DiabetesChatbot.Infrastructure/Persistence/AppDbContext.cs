using DiabetesChatbot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DiabetesChatbot.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Treatment> Treatments => Set<Treatment>();
    public DbSet<MedicalKnowledge> MedicalKnowledge => Set<MedicalKnowledge>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);

        modelBuilder.Entity<Patient>()
            .Property(p => p.Id)
            .HasColumnName("id");
    }
}
