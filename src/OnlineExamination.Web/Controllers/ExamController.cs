using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineExamination.Application.DTOs.Exam;
using OnlineExamination.Application.Services;

namespace OnlineExamination.Web.Controllers;

/// <summary>
/// Handles Exam CRUD operations for Teachers.
/// WHY: Only teachers should create/edit/delete exams.
/// The [Authorize(Roles = "Teacher,Admin")] attribute enforces this at the controller level.
/// </summary>
[Authorize(Policy = "ApprovedTeacher")]
public class ExamController : Controller
{
    private readonly IExamService _examService;

    public ExamController(IExamService examService)
    {
        _examService = examService;
    }

    // GET: /Exam
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Admin sees all exams, Teacher sees only their own
        var result = User.IsInRole("Admin")
            ? await _examService.GetAllExamsAsync()
            : await _examService.GetExamsByTeacherAsync(userId);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return View(new List<ExamListDto>());
        }

        return View(result.Data);
    }

    // GET: /Exam/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateExamDto());
    }

    // POST: /Exam/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateExamDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _examService.CreateExamAsync(model, userId);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return View(model);
        }

        TempData["Success"] = "Exam created successfully!";
        return RedirectToAction(nameof(Details), new { id = result.Data });
    }

    // GET: /Exam/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var result = await _examService.GetExamByIdAsync(id);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    // GET: /Exam/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _examService.GetExamByIdAsync(id);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }

        var exam = result.Data!;
        var dto = new CreateExamDto
        {
            Title = exam.Title,
            Description = exam.Description,
            DurationMinutes = exam.DurationMinutes,
            TotalMarks = exam.TotalMarks,
            ScheduledAt = exam.ScheduledAt,
            Status = exam.Status
        };

        ViewBag.ExamId = id;
        return View(dto);
    }

    // POST: /Exam/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, CreateExamDto model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ExamId = id;
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");
        var result = await _examService.UpdateExamAsync(id, model, userId, isAdmin);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            ViewBag.ExamId = id;
            return View(model);
        }

        TempData["Success"] = "Exam updated successfully!";
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST: /Exam/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");
        var result = await _examService.DeleteExamAsync(id, userId, isAdmin);

        if (!result.IsSuccess)
            TempData["Error"] = result.Error;
        else
            TempData["Success"] = "Exam deleted successfully!";

        return RedirectToAction(nameof(Index));
    }

    // POST: /Exam/Publish/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");
        var result = await _examService.PublishExamAsync(id, userId, isAdmin);

        if (!result.IsSuccess)
            TempData["Error"] = result.Error;
        else
            TempData["Success"] = "Exam published! Students can now attempt it.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");
        var result = await _examService.CloseExamAsync(id, userId, isAdmin);

        if (!result.IsSuccess)
            TempData["Error"] = result.Error;
        else
            TempData["Success"] = "Exam closed. No more attempts allowed.";

        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /Exam/Results/{id}
    public async Task<IActionResult> Results(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");
        var result = await _examService.GetExamResultsAsync(id, userId, isAdmin);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }

        ViewBag.ExamId = id;
        return View(result.Data);
    }
}
