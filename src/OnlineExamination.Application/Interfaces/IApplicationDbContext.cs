using Microsoft.EntityFrameworkCore;
using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Application.Interfaces;

/// <summary>
/// Abstraction over the EF Core DbContext.
/// WHY: The Application layer needs to query the database but shouldn't know
/// about EF Core directly. This interface lets us swap the database or mock it in tests.
/// Infrastructure implements this with the real ApplicationDbContext.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Exam> Exams { get; }
    DbSet<Question> Questions { get; }
    DbSet<Option> Options { get; }
    DbSet<ExamAttempt> ExamAttempts { get; }
    DbSet<StudentAnswer> StudentAnswers { get; }
    DbSet<CodingAnswer> CodingAnswers { get; }
    DbSet<ExamResult> ExamResults { get; }
    DbSet<ExamActivityLog> ExamActivityLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
