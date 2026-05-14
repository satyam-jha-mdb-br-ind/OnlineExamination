using OnlineExamination.Domain.Common;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Domain.Entities;

/// <summary>
/// Represents a student's attempt at taking an exam.
/// WHY: When a student starts an exam, we create an ExamAttempt record.
/// This tracks the start time, end time, score, and status of their attempt.
/// 
/// Key design decisions:
/// - StartedAt: Recorded when student clicks "Start Exam" — used for timer calculation.
/// - SubmittedAt: Null until student submits or timer expires.
/// - Score: Calculated upon submission — total marks the student earned.
/// - Status: Tracks whether the attempt is in progress, submitted, or timed out.
/// 
/// One student can only have ONE active attempt per exam (enforced in business logic).
/// </summary>
public class ExamAttempt : BaseEntity
{
    /// <summary>
    /// When the student started this attempt.
    /// Used to calculate remaining time: DurationMinutes - (Now - StartedAt)
    /// </summary>
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// When the attempt was submitted (null if still in progress).
    /// </summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>
    /// Total score earned (calculated on submission).
    /// </summary>
    public int Score { get; set; }

    /// <summary>
    /// Current status of this attempt.
    /// </summary>
    public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;

    // Foreign keys
    public Guid ExamId { get; set; }
    public string StudentId { get; set; } = string.Empty;

    // Navigation properties
    public virtual Exam Exam { get; set; } = null!;
    public virtual ApplicationUser Student { get; set; } = null!;
    public virtual ICollection<StudentAnswer> Answers { get; set; } = new List<StudentAnswer>();
    public virtual ICollection<CodingAnswer> CodingAnswers { get; set; } = new List<CodingAnswer>();
    public virtual ICollection<ExamActivityLog> ActivityLogs { get; set; } = new List<ExamActivityLog>();
    public virtual ExamResult? Result { get; set; }
}
