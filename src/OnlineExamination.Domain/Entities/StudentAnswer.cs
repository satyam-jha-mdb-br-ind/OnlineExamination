using OnlineExamination.Domain.Common;

namespace OnlineExamination.Domain.Entities;

/// <summary>
/// Records a student's answer to a single question during an exam attempt.
/// WHY: We need to track EACH answer individually for:
/// 1. Auto-save — save as the student clicks an option (not just on submit)
/// 2. Scoring — compare selected option against correct option
/// 3. Review — show the student which answers were right/wrong
/// 
/// Key design decisions:
/// - SelectedOptionId is nullable: A student might skip a question.
/// - AnsweredAt: Timestamp when the answer was saved (useful for analytics).
/// - One StudentAnswer per Question per Attempt (enforced by unique index).
/// </summary>
public class StudentAnswer : BaseEntity
{
    /// <summary>
    /// Which option the student selected (null if skipped).
    /// </summary>
    public Guid? SelectedOptionId { get; set; }

    /// <summary>
    /// When this answer was recorded/updated.
    /// </summary>
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

    // Foreign keys
    public Guid AttemptId { get; set; }
    public Guid QuestionId { get; set; }

    // Navigation properties
    public virtual ExamAttempt Attempt { get; set; } = null!;
    public virtual Question Question { get; set; } = null!;
    public virtual Option? SelectedOption { get; set; }
}
