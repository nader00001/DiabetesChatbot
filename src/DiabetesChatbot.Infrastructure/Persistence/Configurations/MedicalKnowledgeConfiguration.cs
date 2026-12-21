
using DiabetesChatbot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiabetesChatbot.Infrastructure.Persistence.Configurations;

public sealed class MedicalKnowledgeConfiguration
    : IEntityTypeConfiguration<MedicalKnowledge>
{
    public void Configure(EntityTypeBuilder<MedicalKnowledge> builder)
    {
        builder.ToTable("medical_knowledge");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.QuestionPatterns)
            .HasColumnName("questionpatterns")
            .HasColumnType("text[]")
            .IsRequired();

        builder.Property(x => x.Response)
            .HasColumnName("response")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.Page)
            .HasColumnName("page")
            .IsRequired();

        builder.Property(x => x.Keywords)
            .HasColumnName("keywords")
            .HasColumnType("text[]")
            .IsRequired();

        builder.Property(x => x.Emergency)
            .HasColumnName("emergency")
            .IsRequired();
    }
}
