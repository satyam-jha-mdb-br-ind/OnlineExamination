using OnlineExamination.Domain.Common;

namespace OnlineExamination.Domain.Entities;

/// <summary>
/// Represents one answer option for a multiple-choice question.
/// WHY: Each MCQ question has 4 options, and exactly one is correct.
/// 
/// Example:
///   Question: "What is 2 + 2?"
///   Option A: "3"       (IsCorrect = false)
///   Option B: "4"       (IsCorrect = true)  ← The correct answer
///   Option C: "5"       (IsCorrect = false)
///   Option D: "22"      (IsCorrect = false)
/// 
/// Key design decisions:
/// - IsCorrect: Boolean flag marks the right answer. For MCQ, exactly one option should be true.
/// - OrderIndex: Controls display order (A, B, C, D).
/// </summary>
public class Option : BaseEntity
{
    /// <summary>
    /// The option text (e.g., "New Delhi")
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Is this the correct answer?
    /// </summary>
    public bool IsCorrect { get; set; }

    /// <summary>
    /// Display order within the question (0 = A, 1 = B, etc.)
    /// </summary>
    public int OrderIndex { get; set; }

    // Foreign key to the parent question
    public Guid QuestionId { get; set; }

    // Navigation property
    public virtual Question Question { get; set; } = null!;
}
