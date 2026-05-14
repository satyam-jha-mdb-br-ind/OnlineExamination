using OnlineExamination.Domain.Common;

namespace OnlineExamination.Domain.Entities;

/// <summary>
/// Final result/scorecard for a student's exam attempt.
/// WHY: After exam submission, we calculate and store the final result.
/// This is separate from ExamAttempt because results include analytics
/// (percentage, correct/wrong counts) that are expensive to recalculate.
/// 
/// Key design decisions:
/// - TotalQuestions/CorrectAnswers/WrongAnswers: Pre-calculated for quick display.
/// - Percentage: Stored as decimal for precision (e.g., 87.5%).
/// - IsPassed: Based on a passing threshold (configurable per exam in future).
/// </summary>
public class ExamResult : BaseEntity
{
    /// <summary>
    /// Total marks scored by the student.
    /// </summary>
    public int TotalScore { get; set; }

    /// <summary>
    /// Maximum possible marks for the exam.
    /// </summary>
    public int TotalMarks { get; set; }

    /// <summary>
    /// Score as a percentage (e.g., 87.5).
    /// </summary>
    public decimal Percentage { get; set; }

    /// <summary>
    /// Total number of questions in the exam.
    /// </summary>
    public int TotalQuestions { get; set; }

    /// <summary>
    /// Number of correctly answered questions.
    /// </summary>
    public int CorrectAnswers { get; set; }

    /// <summary>
    /// Number of incorrectly answered questions.
    /// </summary>
    public int WrongAnswers { get; set; }

    /// <summary>
    /// Number of unanswered/skipped questions.
    /// </summary>
    public int UnansweredQuestions { get; set; }

    /// <summary>
    /// Whether the student passed (based on passing percentage).
    /// </summary>
    public bool IsPassed { get; set; }

    /// <summary>
    /// When the result was calculated.
    /// </summary>
    public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key — links to the specific exam attempt
    public Guid AttemptId { get; set; }

    // Navigation property
    public virtual ExamAttempt Attempt { get; set; } = null!;
}
