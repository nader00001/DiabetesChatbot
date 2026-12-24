using DiabetesChatbot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiabetesChatbot.Infrastructure.Persistence.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("patients");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Telephone).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.Telephone).IsUnique();
        builder.Property(x => x.PasswordHash).IsRequired();
        builder.Property(x => x.Sexe).HasMaxLength(10).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(255);
        builder.Property(x => x.TypeDiabete).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.Role).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.Poids).HasPrecision(8, 2);
        builder.Property(x => x.Taille).HasPrecision(8, 2);
    }
}
