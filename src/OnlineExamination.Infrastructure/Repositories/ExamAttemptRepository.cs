using Microsoft.EntityFrameworkCore;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Domain.Entities;
using OnlineExamination.Domain.Enums;
using OnlineExamination.Infrastructure.Data;

namespace OnlineExamination.Infrastructure.Repositories;

public class ExamAttemptRepository : IExamAttemptRepository
{
    private readonly ApplicationDbContext _context;

    public ExamAttemptRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ExamAttempt?> GetAttemptByIdAsync(Guid attemptId)
    {
        return await _context.ExamAttempts
            .Include(a => a.Exam)
            .FirstOrDefaultAsync(a => a.Id == attemptId);
    }

    public async Task<ExamAttempt?> GetActiveAttemptAsync(string studentId, Guid examId)
    {
        return await _context.ExamAttempts
            .FirstOrDefaultAsync(a => a.StudentId == studentId && 
                                      a.ExamId == examId && 
                                      a.Status == AttemptStatus.InProgress);
    }

    public async Task<ExamAttempt?> GetAttemptWithDetailsAsync(Guid attemptId)
    {
        return await _context.ExamAttempts
            .Include(a => a.Exam)
                .ThenInclude(e => e.Questions)
                    .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(a => a.Id == attemptId);
    }

    public async Task<List<ExamAttempt>> GetAttemptsByStudentAsync(string studentId)
    {
        return await _context.ExamAttempts
            .Include(a => a.Exam)
            .Where(a => a.StudentId == studentId)
            .OrderByDescending(a => a.StartedAt)
            .ToListAsync();
    }

    public async Task<List<ExamAttempt>> GetAttemptsByExamAsync(Guid examId)
    {
        return await _context.ExamAttempts
            .Include(a => a.Student)
            .Include(a => a.Exam)
            .Where(a => a.ExamId == examId)
            .OrderByDescending(a => a.SubmittedAt)
            .ToListAsync();
    }

    public async Task AddAttemptAsync(ExamAttempt attempt)
    {
        await _context.ExamAttempts.AddAsync(attempt);
    }

    public void UpdateAttempt(ExamAttempt attempt)
    {
        _context.ExamAttempts.Update(attempt);
    }

    public async Task<StudentAnswer?> GetAnswerAsync(Guid attemptId, Guid questionId)
    {
        return await _context.StudentAnswers
            .FirstOrDefaultAsync(a => a.AttemptId == attemptId && a.QuestionId == questionId);
    }

    public async Task AddAnswerAsync(StudentAnswer answer)
    {
        await _context.StudentAnswers.AddAsync(answer);
    }

    public void UpdateAnswer(StudentAnswer answer)
    {
        _context.StudentAnswers.Update(answer);
    }

    public async Task<List<StudentAnswer>> GetAnswersByAttemptAsync(Guid attemptId)
    {
        return await _context.StudentAnswers
            .Where(a => a.AttemptId == attemptId)
            .ToListAsync();
    }

    public async Task AddResultAsync(ExamResult result)
    {
        await _context.ExamResults.AddAsync(result);
    }

    public async Task<ExamResult?> GetResultByAttemptAsync(Guid attemptId)
    {
        return await _context.ExamResults
            .FirstOrDefaultAsync(r => r.AttemptId == attemptId);
    }

    public async Task AddActivityLogAsync(ExamActivityLog log)
    {
        await _context.ExamActivityLogs.AddAsync(log);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
