using OnlineExamination.Application.DTOs.Question;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.DTOs.Exam;

/// <summary>
/// DTO for displaying full exam details including questions.
/// WHY: The detail/edit view needs everything — exam info + all its questions + options.
/// </summary>
public class ExamDetailDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public int TotalMarks { get; set; }
    public ExamStatus Status { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public List<QuestionDto> Questions { get; set; } = new();
}
