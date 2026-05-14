using OnlineExamination.Application.Common;
using OnlineExamination.Application.DTOs.Question;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Domain.Entities;

namespace OnlineExamination.Application.Services;

/// <summary>
/// Implements Question business logic.
/// WHY: Creating a question involves creating the question AND its options in one go.
/// The service handles this coordination and validation.
/// </summary>
public class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IExamRepository _examRepository;

    public QuestionService(IQuestionRepository questionRepository, IExamRepository examRepository)
    {
        _questionRepository = questionRepository;
        _examRepository = examRepository;
    }

    public async Task<Result<List<QuestionDto>>> GetQuestionsByExamIdAsync(Guid examId)
    {
        var questions = await _questionRepository.GetByExamIdAsync(examId);
        var dtos = questions.OrderBy(q => q.OrderIndex).Select(MapToDto).ToList();
        return Result<List<QuestionDto>>.Success(dtos);
    }

    public async Task<Result<QuestionDto>> GetQuestionByIdAsync(Guid id)
    {
        var question = await _questionRepository.GetByIdWithOptionsAsync(id);
        if (question == null)
            return Result<QuestionDto>.Failure("Question not found.");

        return Result<QuestionDto>.Success(MapToDto(question));
    }

    public async Task<Result<Guid>> CreateQuestionAsync(CreateQuestionDto dto)
    {
        // Verify the exam exists
        var exam = await _examRepository.GetByIdAsync(dto.ExamId);
        if (exam == null)
            return Result<Guid>.Failure("Exam not found.");

        // Validate: MCQ must have at least one correct option
        if (dto.Type == Domain.Enums.QuestionType.MultipleChoice)
        {
            if (!dto.Options.Any(o => o.IsCorrect))
                return Result<Guid>.Failure("MCQ question must have at least one correct answer.");

            if (dto.Options.Count(o => o.IsCorrect) > 1)
                return Result<Guid>.Failure("MCQ question should have exactly one correct answer.");
        }

        // Get the next order index for this exam
        var existingQuestions = await _questionRepository.GetByExamIdAsync(dto.ExamId);
        var nextOrder = existingQuestions.Any() ? existingQuestions.Max(q => q.OrderIndex) + 1 : 1;

        var question = new Question
        {
            Id = Guid.NewGuid(),
            Text = dto.Text,
            Type = dto.Type,
            Marks = dto.Marks,
            Difficulty = dto.Difficulty,
            OrderIndex = nextOrder,
            ExamId = dto.ExamId,
            CreatedAt = DateTime.UtcNow,
            Options = dto.Options.Select((o, index) => new Option
            {
                Id = Guid.NewGuid(),
                Text = o.Text,
                IsCorrect = o.IsCorrect,
                OrderIndex = index,
                CreatedAt = DateTime.UtcNow
            }).ToList()
        };

        await _questionRepository.AddAsync(question);
        await _questionRepository.SaveChangesAsync();

        return Result<Guid>.Success(question.Id);
    }

    public async Task<Result> UpdateQuestionAsync(Guid id, CreateQuestionDto dto)
    {
        var question = await _questionRepository.GetByIdWithOptionsAsync(id);
        if (question == null)
            return Result.Failure("Question not found.");

        // Validate MCQ correct answer
        if (dto.Type == Domain.Enums.QuestionType.MultipleChoice)
        {
            if (!dto.Options.Any(o => o.IsCorrect))
                return Result.Failure("MCQ question must have at least one correct answer.");
        }

        // Update question fields
        question.Text = dto.Text;
        question.Type = dto.Type;
        question.Marks = dto.Marks;
        question.Difficulty = dto.Difficulty;
        question.ModifiedAt = DateTime.UtcNow;

        // Replace options: clear old ones and add new ones
        question.Options.Clear();
        foreach (var (optDto, index) in dto.Options.Select((o, i) => (o, i)))
        {
            question.Options.Add(new Option
            {
                Id = Guid.NewGuid(),
                Text = optDto.Text,
                IsCorrect = optDto.IsCorrect,
                OrderIndex = index,
                CreatedAt = DateTime.UtcNow
            });
        }

        _questionRepository.Update(question);
        await _questionRepository.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> DeleteQuestionAsync(Guid id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null)
            return Result.Failure("Question not found.");

        _questionRepository.Delete(question);
        await _questionRepository.SaveChangesAsync();

        return Result.Success();
    }

    // --- Private helper ---
    private static QuestionDto MapToDto(Question q) => new()
    {
        Id = q.Id,
        Text = q.Text,
        Type = q.Type,
        Marks = q.Marks,
        OrderIndex = q.OrderIndex,
        Difficulty = q.Difficulty,
        ExamId = q.ExamId,
        Options = q.Options?.OrderBy(o => o.OrderIndex).Select(o => new OptionDto
        {
            Id = o.Id,
            Text = o.Text,
            IsCorrect = o.IsCorrect,
            OrderIndex = o.OrderIndex
        }).ToList() ?? new()
    };
}
