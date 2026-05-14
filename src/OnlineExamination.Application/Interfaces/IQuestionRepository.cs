using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Application.Interfaces;

/// <summary>
/// Data access contract for Question operations.
/// WHY: Separates data access from business logic.
/// The service asks "give me questions for this exam" without knowing the SQL/EF query.
/// </summary>
public interface IQuestionRepository
{
    Task<List<Question>> GetByExamIdAsync(Guid examId);
    Task<Question?> GetByIdAsync(Guid id);
    Task<Question?> GetByIdWithOptionsAsync(Guid id);
    Task AddAsync(Question question);
    void Update(Question question);
    void Delete(Question question);
    Task<int> SaveChangesAsync();
}
