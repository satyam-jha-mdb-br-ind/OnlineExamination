using OnlineExamination.Domain.Common;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Domain.Entities;

/// <summary>
/// Logs suspicious activity during an exam attempt (anti-cheating).
/// WHY: We need to track and warn students who try to cheat.
/// Each suspicious action (tab switch, copy attempt, etc.) is logged here.
/// After N violations, the exam is auto-submitted.
/// 
/// Key design decisions:
/// - ActivityType enum: Categorizes the type of suspicious activity.
/// - Details: Optional extra info (e.g., "Switched to Chrome tab").
/// - Timestamp: Exact time the violation occurred.
/// </summary>
public class ExamActivityLog : BaseEntity
{
    /// <summary>
    /// Type of suspicious activity detected.
    /// </summary>
    public ActivityType ActivityType { get; set; }

    /// <summary>
    /// Additional details about the activity (optional).
    /// Example: "Tab switch detected — switched away for 5 seconds"
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Exact timestamp when this activity was detected.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// IP address of the student (for audit trail).
    /// </summary>
    public string? IpAddress { get; set; }

    // Foreign keys
    public Guid AttemptId { get; set; }
    public string StudentId { get; set; } = string.Empty;

    // Navigation properties
    public virtual ExamAttempt Attempt { get; set; } = null!;
    public virtual ApplicationUser Student { get; set; } = null!;
}
