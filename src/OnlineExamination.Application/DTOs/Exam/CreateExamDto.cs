using System.ComponentModel.DataAnnotations;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.DTOs.Exam;

/// <summary>
/// DTO for creating a new exam.
/// WHY: The create form needs Title, Description, Duration, TotalMarks, and Status.
/// </summary>
public class CreateExamDto
{
    [Required(ErrorMessage = "Exam title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    [Display(Name = "Exam Title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Duration is required")]
    [Range(1, 480, ErrorMessage = "Duration must be between 1 and 480 minutes")]
    [Display(Name = "Duration (minutes)")]
    public int DurationMinutes { get; set; }

    [Required(ErrorMessage = "Total marks is required")]
    [Range(1, 1000, ErrorMessage = "Total marks must be between 1 and 1000")]
    [Display(Name = "Total Marks")]
    public int TotalMarks { get; set; }

    [Display(Name = "Scheduled Date/Time")]
    [DataType(DataType.DateTime)]
    public DateTime? ScheduledAt { get; set; }

    [Display(Name = "Status")]
    public ExamStatus Status { get; set; } = ExamStatus.Draft;
}

