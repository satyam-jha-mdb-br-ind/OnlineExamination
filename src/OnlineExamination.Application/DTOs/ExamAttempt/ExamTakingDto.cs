using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.DTOs.ExamAttempt;

/// <summary>
/// DTO for the exam-taking interface.
/// WHY: During the exam, the student sees questions and options but NOT the correct answers.
/// This DTO carefully excludes IsCorrect from options to prevent cheating.
/// </summary>
public class ExamTakingDto
{
    public Guid AttemptId { get; set; }
    public Guid ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public int TotalMarks { get; set; }
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// Remaining seconds (calculated server-side for tamper-proofing).
    /// </summary>
    public int RemainingSeconds { get; set; }

    public List<TakingQuestionDto> Questions { get; set; } = new();
}

/// <summary>
/// Question as seen by the student during the exam.
/// Note: Options do NOT include IsCorrect — that's teacher-only info.
/// </summary>
public class TakingQuestionDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Marks { get; set; }
    public int OrderIndex { get; set; }

    /// <summary>
    /// The option the student has selected (null if unanswered).
    /// Populated from saved StudentAnswer records.
    /// </summary>
    public Guid? SelectedOptionId { get; set; }

    public List<TakingOptionDto> Options { get; set; } = new();
}

/// <summary>
/// Option as seen by the student — NO IsCorrect field!
/// </summary>
public class TakingOptionDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
}
