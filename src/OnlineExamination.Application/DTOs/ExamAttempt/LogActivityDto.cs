using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.DTOs.ExamAttempt;

public class LogActivityDto
{
    public Guid AttemptId { get; set; }
    public ActivityType ActivityType { get; set; }
    public string? Details { get; set; }
}
