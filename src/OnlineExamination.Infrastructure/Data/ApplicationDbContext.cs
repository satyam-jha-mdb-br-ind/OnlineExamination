using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Infrastructure.Data;

/// <summary>
/// The main database context for the application.
/// WHY: Inherits from IdentityDbContext to get all Identity tables (Users, Roles, etc.)
/// AND implements IApplicationDbContext so the Application layer can query data
/// without knowing about EF Core.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Domain entity DbSets
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Option> Options => Set<Option>();
    public DbSet<ExamAttempt> ExamAttempts => Set<ExamAttempt>();
    public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();
    public DbSet<CodingAnswer> CodingAnswers => Set<CodingAnswer>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<ExamActivityLog> ExamActivityLogs => Set<ExamActivityLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // MUST call base — this sets up all Identity tables
        base.OnModelCreating(builder);

        // Apply all entity configurations from this assembly
        // WHY: Keeps entity configs organized in separate files instead of one giant OnModelCreating
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
