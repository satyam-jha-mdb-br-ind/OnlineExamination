using OnlineExamination.Application.Common;
using OnlineExamination.Application.DTOs.ExamAttempt;

namespace OnlineExamination.Application.Services;

/// <summary>
/// Business logic contract for student exam-taking operations.
/// </summary>
public interface IExamAttemptService
{
    Task<Result<List<AvailableExamDto>>> GetAvailableExamsAsync(string studentId);
    Task<Result<Guid>> StartExamAsync(Guid examId, string studentId);
    Task<Result<ExamTakingDto>> GetExamForTakingAsync(Guid attemptId, string studentId);
    Task<Result> SaveAnswerAsync(SaveAnswerDto dto, string studentId);
    Task<Result> LogActivityAsync(LogActivityDto dto, string studentId, string? ipAddress);
    Task<Result<int>> GetRemainingTimeAsync(Guid attemptId, string studentId);
    Task<Result<ExamResultDto>> SubmitExamAsync(Guid attemptId, string studentId);
    Task<Result<ExamResultDto>> GetResultAsync(Guid attemptId, string studentId);
    Task<Result<List<ReviewQuestionDto>>> GetReviewAsync(Guid attemptId, string studentId);
}
