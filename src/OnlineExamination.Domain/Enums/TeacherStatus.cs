namespace OnlineExamination.Domain.Enums;

/// <summary>
/// Represents the lifecycle status of a Teacher account.
/// WHY: Simple boolean IsApproved is not enough for professional systems.
/// We need to track different states like Suspended or Blocked.
/// </summary>
public enum TeacherStatus
{
    /// <summary>
    /// Initial state after registration. No access to teacher features.
    /// </summary>
    PendingApproval = 0,

    /// <summary>
    /// Admin has verified and approved the teacher. Full access.
    /// </summary>
    Approved = 1,

    /// <summary>
    /// Admin has rejected the application. No access.
    /// </summary>
    Rejected = 2,

    /// <summary>
    /// Temporarily disabled (e.g., for investigation). No access.
    /// </summary>
    Suspended = 3,

    /// <summary>
    /// Permanently banned. No access.
    /// </summary>
    Blocked = 4
}
