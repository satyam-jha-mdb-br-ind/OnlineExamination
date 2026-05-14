using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.DTOs.ExamAttempt;

/// <summary>
/// DTO for displaying a published exam to students.
/// WHY: Students see a simplified view — no correct answers, no teacher-only data.
/// </summary>
public class AvailableExamDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public int TotalMarks { get; set; }
    public int QuestionCount { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public DateTime? ScheduledAt { get; set; }

    /// <summary>
    /// Whether this student has already attempted this exam.
    /// </summary>
    public bool HasAttempted { get; set; }

    /// <summary>
    /// If attempted, what was the status?
    /// </summary>
    public AttemptStatus? AttemptStatus { get; set; }
}
