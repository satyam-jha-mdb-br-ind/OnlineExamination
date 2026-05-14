using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Domain.Enums;
using System.Security.Claims;

namespace OnlineExamination.Web.Controllers;

/// <summary>
/// Administrative controls for managing users and system settings.
/// WHY: Only users in the "Admin" role should access this.
/// </summary>
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ITeacherService _teacherService;

    public AdminController(ITeacherService teacherService)
    {
        _teacherService = teacherService;
    }

    // GET: /Admin/Teachers
    [HttpGet]
    public async Task<IActionResult> Teachers()
    {
        var result = await _teacherService.GetAllTeachersAsync();
        
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Index", "Dashboard");
        }

        return View(result.Data);
    }

    // POST: /Admin/UpdateTeacherStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTeacherStatus(string teacherId, TeacherStatus status, string? reason = null)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _teacherService.UpdateTeacherStatusAsync(teacherId, status, adminId, reason);

        if (result.IsSuccess)
        {
            TempData["Success"] = $"Teacher status updated to {status}.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Teachers));
    }
}
