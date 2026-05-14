using Microsoft.AspNetCore.Identity;
using OnlineExamination.Domain.Entities;
using OnlineExamination.Domain.Enums;
using System.Security.Claims;

namespace OnlineExamination.Web.Middleware;

/// <summary>
/// Middleware to enforce teacher approval status on every request.
/// WHY: Even if a teacher is already logged in, we need to kick them out 
/// immediately if an Admin blocks or suspends their account.
/// Identity's SecurityStamp validation can take up to 30 mins by default.
/// This middleware provides REAL-TIME enforcement.
/// </summary>
public class TeacherApprovalMiddleware
{
    private readonly RequestDelegate _next;

    public TeacherApprovalMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        if (context.User.Identity?.IsAuthenticated == true && context.User.IsInRole("Teacher"))
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                var user = await userManager.FindByIdAsync(userId);
                
                // If user doesn't exist, is blocked, or is no longer approved
                if (user == null || !user.IsApproved || user.Status != TeacherStatus.Approved)
                {
                    // Force sign out
                    await signInManager.SignOutAsync();
                    
                    // Redirect to login with a message (via query string or TempData if possible)
                    // Note: TempData might not work well in middleware depending on where it's placed
                    context.Response.Redirect("/Auth/Login?error=AccountStatusChanged");
                    return;
                }
            }
        }

        await _next(context);
    }
}
