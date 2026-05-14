using Microsoft.AspNetCore.Identity;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Domain.Entities;

/// <summary>
/// Extends the built-in IdentityUser with our custom fields.
/// WHY: ASP.NET Core Identity gives us authentication for free (login, password hashing, etc).
/// But we need extra fields like FullName for our business logic.
/// 
/// NOTE: This entity lives in Domain because it's a core business concept.
/// The Identity dependency here is a pragmatic tradeoff — IdentityUser is essentially
/// a base class for our user, not an infrastructure concern.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Full display name (e.g., "Amit Sharma")
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? StudentId { get; set; }

    // --- Teacher Approval System Fields ---
    // WHY: To restrict teacher access until manual verification by Admin.
    
    /// <summary>
    /// Current lifecycle status of the teacher.
    /// Defaults to PendingApproval for new registrations.
    /// </summary>
    public TeacherStatus Status { get; set; } = TeacherStatus.PendingApproval;

    public bool IsApproved { get; set; } = false;
    public string? ApprovedById { get; set; }
    public DateTime? ApprovedDate { get; set; }

    public bool IsBlocked { get; set; } = false;
    public DateTime? BlockedDate { get; set; }
    public string? BlockReason { get; set; }

    // Navigation properties
    public virtual ICollection<Exam> CreatedExams { get; set; } = new List<Exam>();
    public virtual ICollection<ExamAttempt> ExamAttempts { get; set; } = new List<ExamAttempt>();
    public virtual ICollection<ExamActivityLog> ActivityLogs { get; set; } = new List<ExamActivityLog>();
}
