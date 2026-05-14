using OnlineExamination.Domain.Common;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Domain.Entities;

/// <summary>
/// Represents a single question within an exam.
/// WHY: Exams are made up of questions. Each question has a type (MCQ for now),
/// belongs to exactly one exam, and has multiple options.
/// 
/// Key design decisions:
/// - OrderIndex: Controls the display order within an exam.
/// - Marks: Each question can have different marks (e.g., hard = 5, easy = 1).
/// - QuestionType: Defaults to MCQ but designed for future question types.
/// </summary>
public class Question : BaseEntity
{
    /// <summary>
    /// The question text (e.g., "What is the capital of India?")
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Type of question — MCQ, TrueFalse, etc.
    /// </summary>
    public QuestionType Type { get; set; } = QuestionType.MultipleChoice;

    /// <summary>
    /// How many marks this question is worth.
    /// </summary>
    public int Marks { get; set; } = 1;

    /// <summary>
    /// Display order within the exam (1, 2, 3, ...)
    /// </summary>
    public int OrderIndex { get; set; }

    /// <summary>
    /// Difficulty level for analytics and balanced exam creation.
    /// </summary>
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;

    // Foreign key to the parent exam
    public Guid ExamId { get; set; }

    // Navigation properties
    public virtual Exam Exam { get; set; } = null!;
    public virtual ICollection<Option> Options { get; set; } = new List<Option>();
    public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    public virtual ICollection<CodingAnswer> CodingAnswers { get; set; } = new List<CodingAnswer>();
}
