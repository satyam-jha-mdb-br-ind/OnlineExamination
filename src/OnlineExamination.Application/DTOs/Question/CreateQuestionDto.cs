using System.ComponentModel.DataAnnotations;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.DTOs.Question;

/// <summary>
/// DTO for creating a question with its options.
/// WHY: When a teacher adds a question, they also define the options in the same form.
/// This DTO bundles the question + options together for a single form submission.
/// </summary>
public class CreateQuestionDto
{
    [Required(ErrorMessage = "Question text is required")]
    [StringLength(2000, ErrorMessage = "Question text cannot exceed 2000 characters")]
    [Display(Name = "Question")]
    public string Text { get; set; } = string.Empty;

    [Display(Name = "Question Type")]
    public QuestionType Type { get; set; } = QuestionType.MultipleChoice;

    [Required]
    [Range(1, 100, ErrorMessage = "Marks must be between 1 and 100")]
    [Display(Name = "Marks")]
    public int Marks { get; set; } = 1;

    [Display(Name = "Difficulty")]
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;

    /// <summary>
    /// The exam this question belongs to.
    /// </summary>
    public Guid ExamId { get; set; }

    /// <summary>
    /// The options for this MCQ question.
    /// For MCQ, we expect exactly 4 options with one marked as correct.
    /// </summary>
    public List<CreateOptionDto> Options { get; set; } = new()
    {
        new(), new(), new(), new()  // Default 4 empty options
    };
}

/// <summary>
/// DTO for a single option within a question.
/// </summary>
public class CreateOptionDto
{
    [Required(ErrorMessage = "Option text is required")]
    [StringLength(500, ErrorMessage = "Option text cannot exceed 500 characters")]
    public string Text { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
}
