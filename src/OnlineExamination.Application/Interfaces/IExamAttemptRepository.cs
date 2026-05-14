using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Application.Interfaces;

/// <summary>
/// Data access contract for ExamAttempt and related operations.
/// WHY: Exam-taking involves multiple entities (Attempt, StudentAnswer, ExamResult).
/// This repository handles all of them in one place for transactional consistency.
/// </summary>
public interface IExamAttemptRepository
{
    // --- Exam Attempts ---
    Task<ExamAttempt?> GetAttemptByIdAsync(Guid attemptId);
    Task<ExamAttempt?> GetActiveAttemptAsync(string studentId, Guid examId);
    Task<ExamAttempt?> GetAttemptWithDetailsAsync(Guid attemptId);
    Task<List<ExamAttempt>> GetAttemptsByStudentAsync(string studentId);
    Task<List<ExamAttempt>> GetAttemptsByExamAsync(Guid examId);
    Task AddAttemptAsync(ExamAttempt attempt);
    void UpdateAttempt(ExamAttempt attempt);

    // --- Student Answers ---
    Task<StudentAnswer?> GetAnswerAsync(Guid attemptId, Guid questionId);
    Task AddAnswerAsync(StudentAnswer answer);
    void UpdateAnswer(StudentAnswer answer);
    Task<List<StudentAnswer>> GetAnswersByAttemptAsync(Guid attemptId);

    // --- Results ---
    Task AddResultAsync(ExamResult result);
    Task<ExamResult?> GetResultByAttemptAsync(Guid attemptId);
    
    // --- Activity Logs ---
    Task AddActivityLogAsync(ExamActivityLog log);

    Task<int> SaveChangesAsync();
}
