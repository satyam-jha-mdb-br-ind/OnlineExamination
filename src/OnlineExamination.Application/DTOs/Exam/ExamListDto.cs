using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.DTOs.Exam;

/// <summary>
/// DTO for displaying an exam in a list (summary view).
/// WHY: List views don't need all exam details (like questions).
/// This lightweight DTO keeps the list fast and focused.
/// </summary>
public class ExamListDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public int TotalMarks { get; set; }
    public ExamStatus Status { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public int QuestionCount { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
