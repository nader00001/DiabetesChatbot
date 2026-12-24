using DiabetesChatbot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiabetesChatbot.Infrastructure.Persistence.Configurations;

public class TreatmentConfiguration : IEntityTypeConfiguration<Treatment>
{
    public void Configure(EntityTypeBuilder<Treatment> builder)
    {
        builder.ToTable("treatments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.MedicamentNom).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Dosage).HasMaxLength(100).IsRequired();
        builder.Property(x => x.UniteDosage).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Frequence).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
        builder.HasOne(x => x.Patient).WithMany(x => x.Treatments).HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Cascade);
    }
}
