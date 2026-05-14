using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core Fluent API configuration for the Exam entity.
/// WHY: Fluent API > Data Annotations because:
/// 1. Keeps entities clean (no EF attributes in Domain layer)
/// 2. More powerful (can define indexes, relationships, etc.)
/// 3. All DB concerns stay in Infrastructure where they belong
/// </summary>
public class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Description)
            .HasMaxLength(1000);

        builder.Property(e => e.DurationMinutes)
            .IsRequired();

        builder.Property(e => e.TotalMarks)
            .IsRequired();

        builder.Property(e => e.Status)
            .IsRequired();

        // Relationship: Exam → CreatedBy (Teacher)
        builder.HasOne(e => e.CreatedBy)
            .WithMany(u => u.CreatedExams)
            .HasForeignKey(e => e.CreatedById)
            .OnDelete(DeleteBehavior.Restrict); // Don't delete exams if teacher is deleted

        // Relationship: Exam → Questions (one-to-many)
        builder.HasMany(e => e.Questions)
            .WithOne(q => q.Exam)
            .HasForeignKey(q => q.ExamId)
            .OnDelete(DeleteBehavior.Cascade); // Delete questions when exam is deleted

        builder.HasIndex(e => e.CreatedById);
        builder.HasIndex(e => e.Status);
    }
}
