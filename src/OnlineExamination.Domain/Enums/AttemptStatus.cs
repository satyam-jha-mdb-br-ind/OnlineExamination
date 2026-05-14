namespace OnlineExamination.Domain.Enums;

/// <summary>
/// Status of a student's exam attempt.
/// WHY: We need to track whether a student is still taking the exam,
/// has submitted voluntarily, or the timer expired.
/// </summary>
public enum AttemptStatus
{
    InProgress = 0,    // Student is currently taking the exam
    Submitted = 1,     // Student clicked "Submit"
    TimedOut = 2       // Timer expired — auto-submitted by the system
}
