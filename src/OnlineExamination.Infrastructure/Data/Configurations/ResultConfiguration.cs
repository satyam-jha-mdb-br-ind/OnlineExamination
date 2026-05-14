using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Infrastructure.Data.Configurations;

public class ResultConfiguration : IEntityTypeConfiguration<ExamResult>
{
    public void Configure(EntityTypeBuilder<ExamResult> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Percentage)
            .HasPrecision(5, 2); // 999.99 max

        // One result per attempt
        builder.HasOne(r => r.Attempt)
            .WithOne(a => a.Result)
            .HasForeignKey<ExamResult>(r => r.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => r.AttemptId).IsUnique();
    }
}
