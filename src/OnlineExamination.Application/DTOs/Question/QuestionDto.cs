using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.DTOs.Question;

/// <summary>
/// DTO for displaying a question with its options.
/// WHY: Used in exam detail views and exam-taking interface.
/// </summary>
public class QuestionDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Marks { get; set; }
    public int OrderIndex { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public Guid ExamId { get; set; }

    public List<OptionDto> Options { get; set; } = new();
}

/// <summary>
/// DTO for displaying an option.
/// Note: IsCorrect is included here for teacher views.
/// In student exam-taking views, we'll use a different DTO that hides IsCorrect.
/// </summary>
public class OptionDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int OrderIndex { get; set; }
}
