namespace OnlineExamination.Application.DTOs.ExamAttempt;

/// <summary>
/// DTO for auto-saving a student's answer via API.
/// WHY: As the student clicks an option, we immediately save it via AJAX.
/// No page reload needed — just a lightweight API call.
/// </summary>
public class SaveAnswerDto
{
    public Guid AttemptId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid SelectedOptionId { get; set; }
}
