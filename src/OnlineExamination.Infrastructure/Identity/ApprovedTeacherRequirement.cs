using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using OnlineExamination.Domain.Entities;
using System.Security.Claims;

namespace OnlineExamination.Infrastructure.Identity;

/// <summary>
/// Requirement for a teacher to be approved by an admin.
/// WHY: This allows us to use [Authorize(Policy = "ApprovedTeacher")] in controllers.
/// </summary>
public class ApprovedTeacherRequirement : IAuthorizationRequirement
{
}

/// <summary>
/// Handler for ApprovedTeacherRequirement.
/// WHY: This contains the actual logic to check if a user is both a teacher and approved.
/// </summary>
public class ApprovedTeacherHandler : AuthorizationHandler<ApprovedTeacherRequirement>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ApprovedTeacherHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, 
        ApprovedTeacherRequirement requirement)
    {
        var user = await _userManager.GetUserAsync(context.User);

        if (user == null)
        {
            return;
        }

        // Admin has bypass authority
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return;
        }

        // Check if user is a Teacher AND is approved
        if (context.User.IsInRole("Teacher") && user.IsApproved)
        {
            context.Succeed(requirement);
        }
    }
}
