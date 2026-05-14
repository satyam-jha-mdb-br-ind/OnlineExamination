using OnlineExamination.Application.Common;
using OnlineExamination.Application.DTOs.Exam;
using OnlineExamination.Application.DTOs.ExamAttempt;

namespace OnlineExamination.Application.Services;

/// <summary>
/// Business logic contract for Exam operations.
/// WHY: Controllers call service methods, not repository methods directly.
/// Services contain the business rules (validation, authorization, mapping).
/// </summary>
public interface IExamService
{
    Task<Result<List<ExamListDto>>> GetAllExamsAsync();
    Task<Result<List<ExamListDto>>> GetExamsByTeacherAsync(string teacherId);
    Task<Result<ExamDetailDto>> GetExamByIdAsync(Guid id);
    Task<Result<Guid>> CreateExamAsync(CreateExamDto dto, string teacherId);
    Task<Result> UpdateExamAsync(Guid id, CreateExamDto dto, string teacherId, bool isAdmin = false);
    Task<Result> DeleteExamAsync(Guid id, string teacherId, bool isAdmin = false);
    Task<Result> PublishExamAsync(Guid id, string teacherId, bool isAdmin = false);
    Task<Result> CloseExamAsync(Guid id, string teacherId, bool isAdmin = false);
    Task<Result<List<ExamAttemptDto>>> GetExamResultsAsync(Guid examId, string teacherId, bool isAdmin = false);
}
