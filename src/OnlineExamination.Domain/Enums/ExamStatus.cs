namespace OnlineExamination.Domain.Enums;

/// <summary>
/// Represents the lifecycle of an exam.
/// WHY: Teachers create exams as Draft, publish when ready, then close after the exam period.
/// This prevents students from seeing incomplete exams.
/// </summary>
public enum ExamStatus
{
    Draft = 0,      // Teacher is still building the exam
    Published = 1,  // Exam is live — students can attempt it
    Closed = 2      // Exam period is over — no more attempts allowed
}
