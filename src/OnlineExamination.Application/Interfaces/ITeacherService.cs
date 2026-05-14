using OnlineExamination.Application.Common;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.Interfaces;

public interface ITeacherService
{
    Task<Result<List<TeacherManagementDto>>> GetAllTeachersAsync();
    Task<Result<bool>> UpdateTeacherStatusAsync(string teacherId, TeacherStatus status, string? adminId, string? reason = null);
    Task<Result<TeacherDetailsDto>> GetTeacherDetailsAsync(string teacherId);
}

public class TeacherManagementDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public TeacherStatus Status { get; set; }
    public DateTime RegistrationDate { get; set; }
    public int ExamCount { get; set; }
}

public class TeacherDetailsDto : TeacherManagementDto
{
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public bool IsApproved { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public bool IsBlocked { get; set; }
    public string? BlockReason { get; set; }
}
