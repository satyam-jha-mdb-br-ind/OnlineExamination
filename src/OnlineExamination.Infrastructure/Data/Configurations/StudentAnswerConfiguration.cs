using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Infrastructure.Data.Configurations;

public class StudentAnswerConfiguration : IEntityTypeConfiguration<StudentAnswer>
{
    public void Configure(EntityTypeBuilder<StudentAnswer> builder)
    {
        builder.HasKey(sa => sa.Id);

        // Relationship: Answer → Question
        builder.HasOne(sa => sa.Question)
            .WithMany(q => q.StudentAnswers)
            .HasForeignKey(sa => sa.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship: Answer → SelectedOption (nullable — student may skip)
        builder.HasOne(sa => sa.SelectedOption)
            .WithMany()
            .HasForeignKey(sa => sa.SelectedOptionId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        // Unique: One answer per question per attempt
        builder.HasIndex(sa => new { sa.AttemptId, sa.QuestionId }).IsUnique();
    }
}
