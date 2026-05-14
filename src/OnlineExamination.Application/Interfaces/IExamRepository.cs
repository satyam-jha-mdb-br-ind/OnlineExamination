using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Application.Interfaces;

/// <summary>
/// Data access contract for Exam operations.
/// WHY: Services define WHAT data they need; repositories handle HOW to get it.
/// This separation means we can change the query strategy without touching business logic.
/// </summary>
public interface IExamRepository
{
    Task<List<Exam>> GetAllAsync();
    Task<List<Exam>> GetByCreatorIdAsync(string creatorId);
    Task<Exam?> GetByIdAsync(Guid id);
    Task<Exam?> GetByIdWithQuestionsAsync(Guid id);
    Task AddAsync(Exam exam);
    void Update(Exam exam);
    void Delete(Exam exam);
    Task<int> SaveChangesAsync();
}
