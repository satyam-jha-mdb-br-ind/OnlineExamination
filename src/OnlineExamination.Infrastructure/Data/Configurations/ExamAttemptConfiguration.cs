using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Infrastructure.Data.Configurations;

public class ExamAttemptConfiguration : IEntityTypeConfiguration<ExamAttempt>
{
    public void Configure(EntityTypeBuilder<ExamAttempt> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.StartedAt)
            .IsRequired();

        builder.Property(a => a.Status)
            .IsRequired();

        // Relationship: Attempt → Exam
        builder.HasOne(a => a.Exam)
            .WithMany(e => e.ExamAttempts)
            .HasForeignKey(a => a.ExamId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship: Attempt → Student
        builder.HasOne(a => a.Student)
            .WithMany(u => u.ExamAttempts)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship: Attempt → Answers
        builder.HasMany(a => a.Answers)
            .WithOne(sa => sa.Attempt)
            .HasForeignKey(sa => sa.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relationship: Attempt → CodingAnswers
        builder.HasMany(a => a.CodingAnswers)
            .WithOne(ca => ca.Attempt)
            .HasForeignKey(ca => ca.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique index: One active attempt per student per exam
        builder.HasIndex(a => new { a.StudentId, a.ExamId });
    }
}
