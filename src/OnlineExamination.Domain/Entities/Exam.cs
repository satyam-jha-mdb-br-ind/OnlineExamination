using OnlineExamination.Domain.Common;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Domain.Entities;

/// <summary>
/// Represents an exam/test created by a Teacher.
/// WHY: This is the central entity — everything revolves around exams.
/// A teacher creates an exam, adds questions to it, and students attempt it.
/// 
/// Key design decisions:
/// - DurationMinutes: Stored as int, not TimeSpan, for simplicity in DB and JS timer.
/// - Status: Uses ExamStatus enum to control the lifecycle (Draft → Published → Closed).
/// - CreatedById: Links to the teacher who created this exam.
/// </summary>
public class Exam : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>
    /// How long students have to complete the exam (in minutes).
    /// Example: 60 = 1 hour exam
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Total marks for the entire exam.
    /// This is calculated from questions but stored for quick access.
    /// </summary>
    public int TotalMarks { get; set; }

    /// <summary>
    /// Controls whether students can see/attempt this exam.
    /// </summary>
    public ExamStatus Status { get; set; } = ExamStatus.Draft;

    /// <summary>
    /// Optional: When the exam is scheduled to start.
    /// </summary>
    public DateTime? ScheduledAt { get; set; }

    // Foreign key to the teacher who created this exam
    public string CreatedById { get; set; } = string.Empty;

    // Navigation properties
    public virtual ApplicationUser CreatedBy { get; set; } = null!;
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    public virtual ICollection<ExamAttempt> ExamAttempts { get; set; } = new List<ExamAttempt>();
}
