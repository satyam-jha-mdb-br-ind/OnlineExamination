using Microsoft.EntityFrameworkCore;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Domain.Entities;
using OnlineExamination.Infrastructure.Data;

namespace OnlineExamination.Infrastructure.Repositories;

/// <summary>
/// Implements IExamRepository using Entity Framework Core.
/// WHY: The Application layer defined WHAT data it needs (the interface).
/// This class defines HOW to get it (EF Core queries).
/// If you ever switch from SQL Server to PostgreSQL, only this layer changes.
/// </summary>
public class ExamRepository : IExamRepository
{
    private readonly ApplicationDbContext _context;

    public ExamRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Exam>> GetAllAsync()
    {
        return await _context.Exams
            .Include(e => e.CreatedBy)
            .Include(e => e.Questions)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Exam>> GetByCreatorIdAsync(string creatorId)
    {
        return await _context.Exams
            .Include(e => e.CreatedBy)
            .Include(e => e.Questions)
            .Where(e => e.CreatedById == creatorId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task<Exam?> GetByIdAsync(Guid id)
    {
        return await _context.Exams
            .Include(e => e.CreatedBy)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Exam?> GetByIdWithQuestionsAsync(Guid id)
    {
        return await _context.Exams
            .Include(e => e.CreatedBy)
            .Include(e => e.Questions)
                .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task AddAsync(Exam exam)
    {
        await _context.Exams.AddAsync(exam);
    }

    public void Update(Exam exam)
    {
        _context.Exams.Update(exam);
    }

    public void Delete(Exam exam)
    {
        _context.Exams.Remove(exam);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
