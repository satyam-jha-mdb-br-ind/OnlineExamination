using OnlineExamination.Application.Common;
using OnlineExamination.Application.DTOs.Exam;
using OnlineExamination.Application.DTOs.ExamAttempt;
using OnlineExamination.Application.DTOs.Question;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Domain.Entities;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.Services;

/// <summary>
/// Implements Exam business logic.
/// WHY: This is where all the "smart" logic lives — validation, authorization checks,
/// entity ↔ DTO mapping, and orchestrating repository calls.
/// Controllers stay thin (just HTTP concerns), services stay testable.
/// </summary>
public class ExamService : IExamService
{
    private readonly IExamRepository _examRepository;
    private readonly IExamAttemptRepository _attemptRepository;

    public ExamService(IExamRepository examRepository, IExamAttemptRepository attemptRepository)
    {
        _examRepository = examRepository;
        _attemptRepository = attemptRepository;
    }

    public async Task<Result<List<ExamListDto>>> GetAllExamsAsync()
    {
        var exams = await _examRepository.GetAllAsync();
        var dtos = exams.Select(MapToListDto).ToList();
        return Result<List<ExamListDto>>.Success(dtos);
    }

    public async Task<Result<List<ExamListDto>>> GetExamsByTeacherAsync(string teacherId)
    {
        var exams = await _examRepository.GetByCreatorIdAsync(teacherId);
        var dtos = exams.Select(MapToListDto).ToList();
        return Result<List<ExamListDto>>.Success(dtos);
    }

    public async Task<Result<ExamDetailDto>> GetExamByIdAsync(Guid id)
    {
        var exam = await _examRepository.GetByIdWithQuestionsAsync(id);
        if (exam == null)
            return Result<ExamDetailDto>.Failure("Exam not found.");

        var dto = new ExamDetailDto
        {
            Id = exam.Id,
            Title = exam.Title,
            Description = exam.Description,
            DurationMinutes = exam.DurationMinutes,
            TotalMarks = exam.TotalMarks,
            Status = exam.Status,
            ScheduledAt = exam.ScheduledAt,
            CreatedByName = exam.CreatedBy?.FullName ?? "Unknown",
            CreatedAt = exam.CreatedAt,
            Questions = exam.Questions.OrderBy(q => q.OrderIndex).Select(q => new QuestionDto
            {
                Id = q.Id,
                Text = q.Text,
                Type = q.Type,
                Marks = q.Marks,
                OrderIndex = q.OrderIndex,
                Difficulty = q.Difficulty,
                ExamId = q.ExamId,
                Options = q.Options.OrderBy(o => o.OrderIndex).Select(o => new OptionDto
                {
                    Id = o.Id,
                    Text = o.Text,
                    IsCorrect = o.IsCorrect,
                    OrderIndex = o.OrderIndex
                }).ToList()
            }).ToList()
        };

        return Result<ExamDetailDto>.Success(dto);
    }

    public async Task<Result<Guid>> CreateExamAsync(CreateExamDto dto, string teacherId)
    {
        var exam = new Exam
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            DurationMinutes = dto.DurationMinutes,
            TotalMarks = dto.TotalMarks,
            ScheduledAt = dto.ScheduledAt,
            Status = dto.Status,
            CreatedById = teacherId,
            CreatedAt = DateTime.UtcNow
        };

        await _examRepository.AddAsync(exam);
        await _examRepository.SaveChangesAsync();

        return Result<Guid>.Success(exam.Id);
    }

    public async Task<Result> UpdateExamAsync(Guid id, CreateExamDto dto, string teacherId, bool isAdmin = false)
    {
        var exam = await _examRepository.GetByIdAsync(id);
        if (exam == null)
            return Result.Failure("Exam not found.");

        if (!isAdmin && exam.CreatedById != teacherId)
            return Result.Failure("You can only edit your own exams.");

        // Allow status updates from the edit form
        // if (exam.Status != ExamStatus.Draft)
        //     return Result.Failure("Only draft exams can be edited.");

        exam.Title = dto.Title;
        exam.Description = dto.Description;
        exam.DurationMinutes = dto.DurationMinutes;
        exam.TotalMarks = dto.TotalMarks;
        exam.ScheduledAt = dto.ScheduledAt;
        exam.Status = dto.Status;
        exam.ModifiedAt = DateTime.UtcNow;

        _examRepository.Update(exam);
        await _examRepository.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> DeleteExamAsync(Guid id, string teacherId, bool isAdmin = false)
    {
        var exam = await _examRepository.GetByIdAsync(id);
        if (exam == null)
            return Result.Failure("Exam not found.");

        if (!isAdmin && exam.CreatedById != teacherId)
            return Result.Failure("You can only delete your own exams.");

        _examRepository.Delete(exam);
        await _examRepository.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> PublishExamAsync(Guid id, string teacherId, bool isAdmin = false)
    {
        var exam = await _examRepository.GetByIdWithQuestionsAsync(id);
        if (exam == null)
            return Result.Failure("Exam not found.");

        if (!isAdmin && exam.CreatedById != teacherId)
            return Result.Failure("You can only publish your own exams.");

        if (exam.Status != ExamStatus.Draft)
            return Result.Failure("Only draft exams can be published.");

        if (!exam.Questions.Any())
            return Result.Failure("Cannot publish an exam with no questions.");

        exam.Status = ExamStatus.Published;
        exam.ModifiedAt = DateTime.UtcNow;

        _examRepository.Update(exam);
        await _examRepository.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> CloseExamAsync(Guid id, string teacherId, bool isAdmin = false)
    {
        var exam = await _examRepository.GetByIdAsync(id);
        if (exam == null)
            return Result.Failure("Exam not found.");

        if (!isAdmin && exam.CreatedById != teacherId)
            return Result.Failure("You can only close your own exams.");

        if (exam.Status != ExamStatus.Published)
            return Result.Failure("Only published exams can be closed.");

        exam.Status = ExamStatus.Closed;
        exam.ModifiedAt = DateTime.UtcNow;

        _examRepository.Update(exam);
        await _examRepository.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<List<ExamAttemptDto>>> GetExamResultsAsync(Guid examId, string teacherId, bool isAdmin = false)
    {
        var exam = await _examRepository.GetByIdAsync(examId);
        if (exam == null) return Result<List<ExamAttemptDto>>.Failure("Exam not found.");

        // Authorization check
        if (!isAdmin && exam.CreatedById != teacherId)
            return Result<List<ExamAttemptDto>>.Failure("Unauthorized.");

        // Get all attempts with results
        var attempts = await _attemptRepository.GetAttemptsByExamAsync(examId);
        
        var dtos = attempts.Select(a => new ExamAttemptDto
        {
            Id = a.Id,
            StudentName = a.Student?.FullName ?? "Unknown",
            StudentEmail = a.Student?.Email ?? "N/A",
            StartedAt = a.StartedAt,
            SubmittedAt = a.SubmittedAt,
            Status = a.Status,
            Score = a.Score,
            TotalMarks = a.Exam.TotalMarks,
            Percentage = a.Exam.TotalMarks > 0 ? Math.Round((decimal)a.Score / a.Exam.TotalMarks * 100, 2) : 0,
            IsPassed = a.Exam.TotalMarks > 0 && ((decimal)a.Score / a.Exam.TotalMarks * 100) >= 40 // Default 40% pass
        }).ToList();

        return Result<List<ExamAttemptDto>>.Success(dtos);
    }

    // --- Private helper to map Entity → ListDto ---
    private static ExamListDto MapToListDto(Exam exam) => new()
    {
        Id = exam.Id,
        Title = exam.Title,
        Description = exam.Description,
        DurationMinutes = exam.DurationMinutes,
        TotalMarks = exam.TotalMarks,
        Status = exam.Status,
        ScheduledAt = exam.ScheduledAt,
        QuestionCount = exam.Questions?.Count ?? 0,
        CreatedByName = exam.CreatedBy?.FullName ?? "Unknown",
        CreatedAt = exam.CreatedAt
    };
}
