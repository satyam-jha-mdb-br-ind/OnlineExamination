using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineExamination.Application.DTOs.Question;
using OnlineExamination.Application.Services;

namespace OnlineExamination.Web.Controllers;

/// <summary>
/// Handles Question CRUD operations.
/// WHY: Questions are always created in the context of an exam.
/// The ExamId is passed along to keep questions linked to their parent exam.
/// </summary>
[Authorize(Policy = "ApprovedTeacher")]
public class QuestionController : Controller
{
    private readonly IQuestionService _questionService;

    public QuestionController(IQuestionService questionService)
    {
        _questionService = questionService;
    }

    // GET: /Question/Create?examId={examId}
    [HttpGet]
    public IActionResult Create(Guid examId)
    {
        var dto = new CreateQuestionDto { ExamId = examId };
        return View(dto);
    }

    // POST: /Question/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateQuestionDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _questionService.CreateQuestionAsync(model);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return View(model);
        }

        TempData["Success"] = "Question added successfully!";
        return RedirectToAction("Details", "Exam", new { id = model.ExamId });
    }

    // GET: /Question/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _questionService.GetQuestionByIdAsync(id);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Index", "Exam");
        }

        var question = result.Data!;
        var dto = new CreateQuestionDto
        {
            Text = question.Text,
            Type = question.Type,
            Marks = question.Marks,
            Difficulty = question.Difficulty,
            ExamId = question.ExamId,
            Options = question.Options.Select(o => new CreateOptionDto
            {
                Text = o.Text,
                IsCorrect = o.IsCorrect
            }).ToList()
        };

        // Ensure we have at least 4 options
        while (dto.Options.Count < 4)
            dto.Options.Add(new CreateOptionDto());

        ViewBag.QuestionId = id;
        return View(dto);
    }

    // POST: /Question/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, CreateQuestionDto model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.QuestionId = id;
            return View(model);
        }

        var result = await _questionService.UpdateQuestionAsync(id, model);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            ViewBag.QuestionId = id;
            return View(model);
        }

        TempData["Success"] = "Question updated successfully!";
        return RedirectToAction("Details", "Exam", new { id = model.ExamId });
    }

    // POST: /Question/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, Guid examId)
    {
        var result = await _questionService.DeleteQuestionAsync(id);

        if (!result.IsSuccess)
            TempData["Error"] = result.Error;
        else
            TempData["Success"] = "Question deleted successfully!";

        return RedirectToAction("Details", "Exam", new { id = examId });
    }
}
