using OnlineExamination.Application.Common;
using OnlineExamination.Application.DTOs.Question;

namespace OnlineExamination.Application.Services;

/// <summary>
/// Business logic contract for Question operations.
/// </summary>
public interface IQuestionService
{
    Task<Result<List<QuestionDto>>> GetQuestionsByExamIdAsync(Guid examId);
    Task<Result<QuestionDto>> GetQuestionByIdAsync(Guid id);
    Task<Result<Guid>> CreateQuestionAsync(CreateQuestionDto dto);
    Task<Result> UpdateQuestionAsync(Guid id, CreateQuestionDto dto);
    Task<Result> DeleteQuestionAsync(Guid id);
}
