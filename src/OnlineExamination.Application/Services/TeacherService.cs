using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineExamination.Application.Common;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Domain.Entities;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.Services;

/// <summary>
/// Service for managing teacher accounts and approval workflows.
/// WHY: Separation of concerns. Admin management logic shouldn't be in AuthController.
/// </summary>
public class TeacherService : ITeacherService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IApplicationDbContext _context;

    public TeacherService(UserManager<ApplicationUser> userManager, IApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<Result<List<TeacherManagementDto>>> GetAllTeachersAsync()
    {
        // Get all users in the Teacher role
        var teachers = await _userManager.GetUsersInRoleAsync("Teacher");
        
        var dtos = new List<TeacherManagementDto>();
        
        foreach (var teacher in teachers)
        {
            // Count exams created by this teacher
            var examCount = await _context.Exams.CountAsync(e => e.CreatedById == teacher.Id);
            
            dtos.Add(new TeacherManagementDto
            {
                Id = teacher.Id,
                FullName = teacher.FullName,
                Email = teacher.Email ?? "",
                Status = teacher.Status,
                RegistrationDate = DateTime.Now, // In a real app, we'd have a CreatedAt field in ApplicationUser
                ExamCount = examCount
            });
        }
        
        return Result<List<TeacherManagementDto>>.Success(dtos.OrderByDescending(d => d.RegistrationDate).ToList());
    }

    public async Task<Result<TeacherDetailsDto>> GetTeacherDetailsAsync(string teacherId)
    {
        var user = await _userManager.FindByIdAsync(teacherId);
        if (user == null) return Result<TeacherDetailsDto>.Failure("Teacher not found.");

        var examCount = await _context.Exams.CountAsync(e => e.CreatedById == user.Id);
        
        var approvedBy = user.ApprovedById != null 
            ? (await _userManager.FindByIdAsync(user.ApprovedById))?.FullName 
            : null;

        var dto = new TeacherDetailsDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            Status = user.Status,
            ExamCount = examCount,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            DateOfBirth = user.DateOfBirth,
            IsApproved = user.IsApproved,
            ApprovedBy = approvedBy,
            ApprovedDate = user.ApprovedDate,
            IsBlocked = user.IsBlocked,
            BlockReason = user.BlockReason
        };

        return Result<TeacherDetailsDto>.Success(dto);
    }

    public async Task<Result<bool>> UpdateTeacherStatusAsync(string teacherId, TeacherStatus status, string? adminId, string? reason = null)
    {
        var user = await _userManager.FindByIdAsync(teacherId);
        if (user == null) return Result<bool>.Failure("Teacher not found.");

        user.Status = status;
        
        if (status == TeacherStatus.Approved)
        {
            user.IsApproved = true;
            user.ApprovedById = adminId;
            user.ApprovedDate = DateTime.UtcNow;
            user.IsBlocked = false;
        }
        else if (status == TeacherStatus.Blocked || status == TeacherStatus.Suspended || status == TeacherStatus.Rejected)
        {
            user.IsApproved = false;
            user.IsBlocked = status == TeacherStatus.Blocked;
            user.BlockedDate = status == TeacherStatus.Blocked ? DateTime.UtcNow : null;
            user.BlockReason = reason;
            
            // Log out the user immediately by updating security stamp
            await _userManager.UpdateSecurityStampAsync(user);
        }

        var result = await _userManager.UpdateAsync(user);
        
        if (result.Succeeded)
            return Result<bool>.Success(true);
            
        return Result<bool>.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}
