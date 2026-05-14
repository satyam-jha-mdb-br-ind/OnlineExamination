namespace OnlineExamination.Domain.Enums;

/// <summary>
/// Difficulty level for questions.
/// WHY: Helps teachers create balanced exams with a mix of easy, medium, and hard questions.
/// Also useful for analytics — "How did students perform on hard vs easy questions?"
/// </summary>
public enum DifficultyLevel
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}
