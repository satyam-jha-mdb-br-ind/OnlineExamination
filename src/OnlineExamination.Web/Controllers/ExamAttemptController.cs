using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineExamination.Application.DTOs.ExamAttempt;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Application.Services;

namespace OnlineExamination.Web.Controllers;

/// <summary>
/// Handles all student exam-taking operations.
/// WHY: This is the student's main controller — browse exams, take exams, view results.
/// 
/// It has two types of actions:
/// 1. Page actions (return Views) — for navigation
/// 2. API actions (return JSON) — for auto-save and timer sync (called via AJAX)
/// </summary>
[Authorize(Roles = "Student")]
public class ExamAttemptController : Controller
{
    private readonly IExamAttemptService _attemptService;
    private readonly ICurrentUserService _currentUser;

    public ExamAttemptController(IExamAttemptService attemptService, ICurrentUserService currentUser)
    {
        _attemptService = attemptService;
        _currentUser = currentUser;
    }

    // =====================================================
    // PAGE ACTIONS (return Views)
    // =====================================================

    /// <summary>
    /// GET: /ExamAttempt/AvailableExams
    /// Shows all published exams the student can attempt.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> AvailableExams()
    {
        var studentId = _currentUser.UserId;
        if (string.IsNullOrEmpty(studentId))
            return RedirectToAction("Login", "Auth");

        var result = await _attemptService.GetAvailableExamsAsync(studentId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Index", "Dashboard");
        }

        return View(result.Data);
    }

    /// <summary>
    /// POST: /ExamAttempt/Start/{examId}
    /// Starts a new exam attempt (or resumes an existing in-progress one).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(Guid examId)
    {
        var studentId = _currentUser.UserId;
        if (string.IsNullOrEmpty(studentId))
            return RedirectToAction("Login", "Auth");

        var result = await _attemptService.StartExamAsync(examId, studentId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("AvailableExams");
        }

        // Redirect to the exam-taking page
        return RedirectToAction("TakeExam", new { attemptId = result.Data });
    }

    /// <summary>
    /// GET: /ExamAttempt/TakeExam/{attemptId}
    /// The exam-taking interface with timer, questions, and auto-save.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> TakeExam(Guid attemptId)
    {
        var studentId = _currentUser.UserId;
        if (string.IsNullOrEmpty(studentId))
            return RedirectToAction("Login", "Auth");

        var result = await _attemptService.GetExamForTakingAsync(attemptId, studentId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("AvailableExams");
        }

        return View(result.Data);
    }

    /// <summary>
    /// POST: /ExamAttempt/Submit/{attemptId}
    /// Submits the exam — calculates score and creates result.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(Guid attemptId)
    {
        var studentId = _currentUser.UserId;
        if (string.IsNullOrEmpty(studentId))
            return RedirectToAction("Login", "Auth");

        var result = await _attemptService.SubmitExamAsync(attemptId, studentId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("AvailableExams");
        }

        TempData["Success"] = "Exam submitted successfully!";
        return RedirectToAction("Result", new { attemptId });
    }

    /// <summary>
    /// GET: /ExamAttempt/Result/{attemptId}
    /// Shows the result scorecard after submission.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Result(Guid attemptId)
    {
        var studentId = _currentUser.UserId;
        if (string.IsNullOrEmpty(studentId))
            return RedirectToAction("Login", "Auth");

        var result = await _attemptService.GetResultAsync(attemptId, studentId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("AvailableExams");
        }

        return View(result.Data);
    }

    /// <summary>
    /// GET: /ExamAttempt/Review/{attemptId}
    /// Shows question-by-question review with correct/wrong answers.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Review(Guid attemptId)
    {
        var studentId = _currentUser.UserId;
        if (string.IsNullOrEmpty(studentId))
            return RedirectToAction("Login", "Auth");

        // Get the result first (for summary stats at the top)
        var resultResult = await _attemptService.GetResultAsync(attemptId, studentId);
        if (!resultResult.IsSuccess)
        {
            TempData["Error"] = resultResult.Error;
            return RedirectToAction("AvailableExams");
        }

        var reviewResult = await _attemptService.GetReviewAsync(attemptId, studentId);
        if (!reviewResult.IsSuccess)
        {
            TempData["Error"] = reviewResult.Error;
            return RedirectToAction("AvailableExams");
        }

        // Pass result as ViewBag for summary header
        ViewBag.ExamResult = resultResult.Data;
        return View(reviewResult.Data);
    }

    // =====================================================
    // JSON API ACTIONS (called via AJAX from TakeExam page)
    // =====================================================

    /// <summary>
    /// POST: /ExamAttempt/SaveAnswer (JSON API)
    /// Auto-saves a student's answer when they click an option.
    /// Called via fetch() from the exam-taking page — no page reload.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> SaveAnswer([FromBody] SaveAnswerDto dto)
    {
        var studentId = _currentUser.UserId;
        if (string.IsNullOrEmpty(studentId))
            return Json(new { success = false, error = "Not authenticated." });

        var result = await _attemptService.SaveAnswerAsync(dto, studentId);
        return Json(new { success = result.IsSuccess, error = result.Error });
    }

    /// <summary>
    /// POST: /ExamAttempt/LogActivity (JSON API)
    /// Logs suspicious activity (tab switch, etc.) for anti-cheating.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> LogActivity([FromBody] LogActivityDto dto)
    {
        var studentId = _currentUser.UserId;
        if (string.IsNullOrEmpty(studentId))
            return Json(new { success = false, error = "Not authenticated." });

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _attemptService.LogActivityAsync(dto, studentId, ipAddress);
        return Json(new { success = result.IsSuccess, error = result.Error });
    }

    /// <summary>
    /// GET: /ExamAttempt/RemainingTime/{attemptId} (JSON API)
    /// Returns the remaining seconds for the timer (server-side calculation).
    /// Called periodically to keep the client timer in sync.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> RemainingTime(Guid attemptId)
    {
        var studentId = _currentUser.UserId;
        if (string.IsNullOrEmpty(studentId))
            return Json(new { success = false, error = "Not authenticated." });

        var result = await _attemptService.GetRemainingTimeAsync(attemptId, studentId);
        return Json(new { success = result.IsSuccess, remaining = result.Data, error = result.Error });
    }
}
