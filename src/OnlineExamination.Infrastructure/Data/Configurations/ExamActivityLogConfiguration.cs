using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Infrastructure.Data.Configurations;

public class ExamActivityLogConfiguration : IEntityTypeConfiguration<ExamActivityLog>
{
    public void Configure(EntityTypeBuilder<ExamActivityLog> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.ActivityType)
            .IsRequired();

        builder.Property(l => l.Details)
            .HasMaxLength(500);

        builder.Property(l => l.IpAddress)
            .HasMaxLength(50);

        // Relationship: Log → Attempt
        builder.HasOne(l => l.Attempt)
            .WithMany(a => a.ActivityLogs)
            .HasForeignKey(l => l.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relationship: Log → Student
        builder.HasOne(l => l.Student)
            .WithMany(u => u.ActivityLogs)
            .HasForeignKey(l => l.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => l.AttemptId);
        builder.HasIndex(l => l.StudentId);
    }
}
