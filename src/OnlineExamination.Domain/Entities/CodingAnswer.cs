using OnlineExamination.Domain.Common;

namespace OnlineExamination.Domain.Entities;

/// <summary>
/// Stores a student's code submission for a coding-type question.
/// WHY: Coding questions are different from MCQ — instead of selecting an option,
/// the student writes code. We store the code now; execution via Judge0 comes later.
/// 
/// Key design decisions:
/// - Code: The actual source code the student wrote.
/// - Language: Programming language used (e.g., "csharp", "python", "javascript").
/// - Output/IsCorrect: Populated later when we integrate Judge0 API for execution.
/// </summary>
public class CodingAnswer : BaseEntity
{
    /// <summary>
    /// The source code submitted by the student.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Programming language (e.g., "csharp", "python", "java").
    /// </summary>
    public string Language { get; set; } = string.Empty;

    /// <summary>
    /// Output after code execution (populated by Judge0 in future).
    /// </summary>
    public string? Output { get; set; }

    /// <summary>
    /// Whether the code produced the expected output (set after execution).
    /// </summary>
    public bool? IsCorrect { get; set; }

    /// <summary>
    /// When this code was submitted/saved.
    /// </summary>
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    // Foreign keys
    public Guid AttemptId { get; set; }
    public Guid QuestionId { get; set; }

    // Navigation properties
    public virtual ExamAttempt Attempt { get; set; } = null!;
    public virtual Question Question { get; set; } = null!;
}
