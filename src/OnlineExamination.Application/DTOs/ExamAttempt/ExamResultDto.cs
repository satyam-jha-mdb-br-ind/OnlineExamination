namespace OnlineExamination.Application.DTOs.ExamAttempt;

/// <summary>
/// DTO for displaying exam results to the student.
/// </summary>
public class ExamResultDto
{
    public Guid AttemptId { get; set; }
    public Guid ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int TotalScore { get; set; }
    public int TotalMarks { get; set; }
    public decimal Percentage { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }
    public int UnansweredQuestions { get; set; }
    public bool IsPassed { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public string TimeTaken { get; set; } = string.Empty;
}

/// <summary>
/// DTO for detailed question-by-question review after submission.
/// </summary>
public class ReviewQuestionDto
{
    public int OrderIndex { get; set; }
    public string Text { get; set; } = string.Empty;
    public int Marks { get; set; }
    public bool IsCorrect { get; set; }
    public bool IsUnanswered { get; set; }

    /// <summary>
    /// The option text the student selected (null if skipped).
    /// </summary>
    public string? SelectedOptionText { get; set; }

    /// <summary>
    /// The correct option text.
    /// </summary>
    public string CorrectOptionText { get; set; } = string.Empty;

    public List<ReviewOptionDto> Options { get; set; } = new();
}

public class ReviewOptionDto
{
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public bool IsSelected { get; set; }
}
