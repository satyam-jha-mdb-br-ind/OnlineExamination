using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using OnlineExamination.Application.Interfaces;

namespace OnlineExamination.Infrastructure.Services;

/// <summary>
/// Gets the current logged-in user's info from HttpContext.
/// WHY: Services need to know WHO is making the request (e.g., which teacher is creating an exam).
/// But services shouldn't touch HttpContext directly — that couples them to ASP.NET Core.
/// This class bridges the gap: it reads HttpContext and exposes a clean interface.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId =>
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public string? UserName =>
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name);

    public bool IsInRole(string role) =>
        _httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
}
