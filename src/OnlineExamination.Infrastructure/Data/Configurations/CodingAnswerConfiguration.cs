using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Infrastructure.Data.Configurations;

public class CodingAnswerConfiguration : IEntityTypeConfiguration<CodingAnswer>
{
    public void Configure(EntityTypeBuilder<CodingAnswer> builder)
    {
        builder.HasKey(ca => ca.Id);

        builder.Property(ca => ca.Code)
            .IsRequired();

        builder.Property(ca => ca.Language)
            .IsRequired()
            .HasMaxLength(50);

        // Relationship: CodingAnswer → Question
        builder.HasOne(ca => ca.Question)
            .WithMany(q => q.CodingAnswers)
            .HasForeignKey(ca => ca.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique: One coding answer per question per attempt
        builder.HasIndex(ca => new { ca.AttemptId, ca.QuestionId }).IsUnique();
    }
}
