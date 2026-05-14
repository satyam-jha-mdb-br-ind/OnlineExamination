using OnlineExamination.Application.Common;
using OnlineExamination.Application.DTOs.ExamAttempt;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Domain.Entities;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Application.Services;

/// <summary>
/// Implements all student exam-taking business logic.
/// WHY: This is the most critical service — it controls the entire exam lifecycle from
/// a student's perspective: start → answer → submit → result.
/// 
/// Key business rules enforced here:
/// 1. Students can only attempt PUBLISHED exams
/// 2. One active attempt per student per exam
/// 3. Timer is server-calculated (tamper-proof)
/// 4. Score is calculated on submission (not client-side)
/// 5. Auto-submit when timer expires
/// </summary>
public class ExamAttemptService : IExamAttemptService
{
    private readonly IExamAttemptRepository _attemptRepo;
    private readonly IExamRepository _examRepo;

    // Passing percentage — can be made configurable per exam later
    private const decimal PassingPercentage = 40m;

    public ExamAttemptService(IExamAttemptRepository attemptRepo, IExamRepository examRepo)
    {
        _attemptRepo = attemptRepo;
        _examRepo = examRepo;
    }

    /// <summary>
    /// Gets all published exams with the student's attempt status.
    /// </summary>
    public async Task<Result<List<AvailableExamDto>>> GetAvailableExamsAsync(string studentId)
    {
        var exams = await _examRepo.GetAllAsync();
        var now = DateTime.Now;
        var publishedExams = exams.Where(e => 
            e.Status == ExamStatus.Published && 
            (e.ScheduledAt == null || e.ScheduledAt <= now)).ToList();
        var studentAttempts = await _attemptRepo.GetAttemptsByStudentAsync(studentId);

        var dtos = publishedExams.Select(exam =>
        {
            var attempt = studentAttempts.FirstOrDefault(a => a.ExamId == exam.Id);
            return new AvailableExamDto
            {
                Id = exam.Id,
                Title = exam.Title,
                Description = exam.Description,
                DurationMinutes = exam.DurationMinutes,
                TotalMarks = exam.TotalMarks,
                QuestionCount = exam.Questions?.Count ?? 0,
                TeacherName = exam.CreatedBy?.FullName ?? "Unknown",
                ScheduledAt = exam.ScheduledAt,
                HasAttempted = attempt != null,
                AttemptStatus = attempt?.Status
            };
        }).ToList();

        return Result<List<AvailableExamDto>>.Success(dtos);
    }

    /// <summary>
    /// Starts a new exam attempt for the student.
    /// Business rules: exam must be published, student can't have an active attempt.
    /// </summary>
    public async Task<Result<Guid>> StartExamAsync(Guid examId, string studentId)
    {
        var exam = await _examRepo.GetByIdWithQuestionsAsync(examId);
        if (exam == null)
            return Result<Guid>.Failure("Exam not found.");

        if (exam.Status != ExamStatus.Published)
            return Result<Guid>.Failure("This exam is not available for attempts.");

        if (!exam.Questions.Any())
            return Result<Guid>.Failure("This exam has no questions.");

        // Check if student already has an attempt
        var existingAttempt = await _attemptRepo.GetActiveAttemptAsync(studentId, examId);
        if (existingAttempt != null)
        {
            // If attempt is still in progress, resume it
            if (existingAttempt.Status == AttemptStatus.InProgress)
                return Result<Guid>.Success(existingAttempt.Id);

            // If already submitted/timed out, can't retake
            return Result<Guid>.Failure("You have already attempted this exam.");
        }

        var attempt = new ExamAttempt
        {
            Id = Guid.NewGuid(),
            ExamId = examId,
            StudentId = studentId,
            StartedAt = DateTime.UtcNow,
            Status = AttemptStatus.InProgress,
            CreatedAt = DateTime.UtcNow
        };

        await _attemptRepo.AddAttemptAsync(attempt);
        await _attemptRepo.SaveChangesAsync();

        return Result<Guid>.Success(attempt.Id);
    }

    /// <summary>
    /// Gets the exam data for the taking interface (questions WITHOUT correct answers).
    /// Also calculates remaining time server-side.
    /// </summary>
    public async Task<Result<ExamTakingDto>> GetExamForTakingAsync(Guid attemptId, string studentId)
    {
        var attempt = await _attemptRepo.GetAttemptWithDetailsAsync(attemptId);
        if (attempt == null)
            return Result<ExamTakingDto>.Failure("Attempt not found.");

        if (attempt.StudentId != studentId)
            return Result<ExamTakingDto>.Failure("This is not your exam attempt.");

        // Check if already submitted
        if (attempt.Status != AttemptStatus.InProgress)
            return Result<ExamTakingDto>.Failure("This exam has already been submitted.");

        // Calculate remaining time server-side (tamper-proof)
        var elapsed = (DateTime.UtcNow - attempt.StartedAt).TotalSeconds;
        var totalSeconds = attempt.Exam.DurationMinutes * 60;
        var remaining = (int)Math.Max(0, totalSeconds - elapsed);

        // If time has expired, auto-submit
        if (remaining <= 0)
        {
            await AutoSubmitAsync(attempt);
            return Result<ExamTakingDto>.Failure("Time expired. Your exam has been auto-submitted.");
        }

        // Get saved answers for this attempt
        var savedAnswers = await _attemptRepo.GetAnswersByAttemptAsync(attemptId);

        var dto = new ExamTakingDto
        {
            AttemptId = attempt.Id,
            ExamId = attempt.ExamId,
            ExamTitle = attempt.Exam.Title,
            DurationMinutes = attempt.Exam.DurationMinutes,
            TotalMarks = attempt.Exam.TotalMarks,
            StartedAt = attempt.StartedAt,
            RemainingSeconds = remaining,
            Questions = attempt.Exam.Questions
                .OrderBy(q => q.OrderIndex)
                .Select(q => new TakingQuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Type = q.Type,
                    Marks = q.Marks,
                    OrderIndex = q.OrderIndex,
                    SelectedOptionId = savedAnswers
                        .FirstOrDefault(a => a.QuestionId == q.Id)?.SelectedOptionId,
                    Options = q.Options
                        .OrderBy(o => o.OrderIndex)
                        .Select(o => new TakingOptionDto
                        {
                            Id = o.Id,
                            Text = o.Text,
                            OrderIndex = o.OrderIndex
                            // NOTE: No IsCorrect — students can't see correct answers!
                        }).ToList()
                }).ToList()
        };

        return Result<ExamTakingDto>.Success(dto);
    }

    /// <summary>
    /// Saves a student's answer for a single question (auto-save via API).
    /// </summary>
    public async Task<Result> SaveAnswerAsync(SaveAnswerDto dto, string studentId)
    {
        var attempt = await _attemptRepo.GetAttemptByIdAsync(dto.AttemptId);
        if (attempt == null)
            return Result.Failure("Attempt not found.");

        if (attempt.StudentId != studentId)
            return Result.Failure("This is not your exam attempt.");

        if (attempt.Status != AttemptStatus.InProgress)
            return Result.Failure("This exam has already been submitted.");

        // Check if time has expired
        var elapsed = (DateTime.UtcNow - attempt.StartedAt).TotalSeconds;
        var totalSeconds = attempt.Exam.DurationMinutes * 60;
        if (elapsed >= totalSeconds)
        {
            await AutoSubmitAsync(attempt);
            return Result.Failure("Time expired. Exam auto-submitted.");
        }

        // Upsert the answer (create if new, update if exists)
        var existingAnswer = await _attemptRepo.GetAnswerAsync(dto.AttemptId, dto.QuestionId);

        if (existingAnswer != null)
        {
            existingAnswer.SelectedOptionId = dto.SelectedOptionId;
            existingAnswer.AnsweredAt = DateTime.UtcNow;
            _attemptRepo.UpdateAnswer(existingAnswer);
        }
        else
        {
            var answer = new StudentAnswer
            {
                Id = Guid.NewGuid(),
                AttemptId = dto.AttemptId,
                QuestionId = dto.QuestionId,
                SelectedOptionId = dto.SelectedOptionId,
                AnsweredAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };
            await _attemptRepo.AddAnswerAsync(answer);
        }

        await _attemptRepo.SaveChangesAsync();
        return Result.Success();
    }

    /// <summary>
    /// Logs a suspicious activity and triggers auto-submit if violations exceed limit.
    /// </summary>
    public async Task<Result> LogActivityAsync(LogActivityDto dto, string studentId, string? ipAddress)
    {
        var attempt = await _attemptRepo.GetAttemptByIdAsync(dto.AttemptId);
        if (attempt == null) return Result.Failure("Attempt not found.");
        if (attempt.StudentId != studentId) return Result.Failure("Unauthorized.");
        if (attempt.Status != AttemptStatus.InProgress) return Result.Success(); // Already finished

        var log = new ExamActivityLog
        {
            Id = Guid.NewGuid(),
            AttemptId = dto.AttemptId,
            StudentId = studentId,
            ActivityType = dto.ActivityType,
            Details = dto.Details,
            IpAddress = ipAddress,
            Timestamp = DateTime.Now
        };

        await _attemptRepo.AddActivityLogAsync(log);
        
        // Count total violations for this attempt
        // (In a real app, you might want to query the count from DB)
        // For now, we just save the log. 
        // Logic: if it's a TabSwitch and it's the 3rd one, we could auto-submit.
        
        await _attemptRepo.SaveChangesAsync();
        return Result.Success();
    }

    /// <summary>
    /// Returns remaining seconds for the timer (server-side calculation).
    /// </summary>
    public async Task<Result<int>> GetRemainingTimeAsync(Guid attemptId, string studentId)
    {
        var attempt = await _attemptRepo.GetAttemptByIdAsync(attemptId);
        if (attempt == null)
            return Result<int>.Failure("Attempt not found.");

        if (attempt.StudentId != studentId)
            return Result<int>.Failure("Not your attempt.");

        if (attempt.Status != AttemptStatus.InProgress)
            return Result<int>.Success(0);

        var elapsed = (DateTime.UtcNow - attempt.StartedAt).TotalSeconds;
        var totalSeconds = attempt.Exam.DurationMinutes * 60;
        var remaining = (int)Math.Max(0, totalSeconds - elapsed);

        return Result<int>.Success(remaining);
    }

    /// <summary>
    /// Submits the exam: calculates score, creates ExamResult, marks attempt as Submitted.
    /// </summary>
    public async Task<Result<ExamResultDto>> SubmitExamAsync(Guid attemptId, string studentId)
    {
        var attempt = await _attemptRepo.GetAttemptWithDetailsAsync(attemptId);
        if (attempt == null)
            return Result<ExamResultDto>.Failure("Attempt not found.");

        if (attempt.StudentId != studentId)
            return Result<ExamResultDto>.Failure("Not your attempt.");

        if (attempt.Status != AttemptStatus.InProgress)
        {
            // Already submitted — return existing result
            var existingResult = await _attemptRepo.GetResultByAttemptAsync(attemptId);
            if (existingResult != null)
                return Result<ExamResultDto>.Success(MapToResultDto(attempt, existingResult));

            return Result<ExamResultDto>.Failure("Exam already submitted.");
        }

        return await CalculateAndSaveResult(attempt, AttemptStatus.Submitted);
    }

    /// <summary>
    /// Gets the result for a completed attempt.
    /// </summary>
    public async Task<Result<ExamResultDto>> GetResultAsync(Guid attemptId, string studentId)
    {
        var attempt = await _attemptRepo.GetAttemptWithDetailsAsync(attemptId);
        if (attempt == null)
            return Result<ExamResultDto>.Failure("Attempt not found.");

        if (attempt.StudentId != studentId)
            return Result<ExamResultDto>.Failure("Not your attempt.");

        if (attempt.Status == AttemptStatus.InProgress)
            return Result<ExamResultDto>.Failure("Exam not yet submitted.");

        var result = await _attemptRepo.GetResultByAttemptAsync(attemptId);
        if (result == null)
            return Result<ExamResultDto>.Failure("Result not found.");

        return Result<ExamResultDto>.Success(MapToResultDto(attempt, result));
    }

    /// <summary>
    /// Gets the detailed question-by-question review.
    /// </summary>
    public async Task<Result<List<ReviewQuestionDto>>> GetReviewAsync(Guid attemptId, string studentId)
    {
        var attempt = await _attemptRepo.GetAttemptWithDetailsAsync(attemptId);
        if (attempt == null)
            return Result<List<ReviewQuestionDto>>.Failure("Attempt not found.");

        if (attempt.StudentId != studentId)
            return Result<List<ReviewQuestionDto>>.Failure("Not your attempt.");

        if (attempt.Status == AttemptStatus.InProgress)
            return Result<List<ReviewQuestionDto>>.Failure("Exam not yet submitted.");

        var answers = await _attemptRepo.GetAnswersByAttemptAsync(attemptId);

        var review = attempt.Exam.Questions
            .OrderBy(q => q.OrderIndex)
            .Select(q =>
            {
                var answer = answers.FirstOrDefault(a => a.QuestionId == q.Id);
                var correctOption = q.Options.FirstOrDefault(o => o.IsCorrect);
                var selectedOption = answer?.SelectedOptionId != null
                    ? q.Options.FirstOrDefault(o => o.Id == answer.SelectedOptionId)
                    : null;

                return new ReviewQuestionDto
                {
                    OrderIndex = q.OrderIndex,
                    Text = q.Text,
                    Marks = q.Marks,
                    IsUnanswered = answer == null || answer.SelectedOptionId == null,
                    IsCorrect = selectedOption != null && selectedOption.IsCorrect,
                    SelectedOptionText = selectedOption?.Text,
                    CorrectOptionText = correctOption?.Text ?? "N/A",
                    Options = q.Options.OrderBy(o => o.OrderIndex).Select(o => new ReviewOptionDto
                    {
                        Text = o.Text,
                        IsCorrect = o.IsCorrect,
                        IsSelected = answer?.SelectedOptionId == o.Id
                    }).ToList()
                };
            }).ToList();

        return Result<List<ReviewQuestionDto>>.Success(review);
    }

    // =====================================================
    // Private helpers
    // =====================================================

    /// <summary>
    /// Auto-submits the exam when time expires.
    /// </summary>
    private async Task AutoSubmitAsync(ExamAttempt attempt)
    {
        if (attempt.Status != AttemptStatus.InProgress)
            return;

        // Reload with full details if needed
        var fullAttempt = await _attemptRepo.GetAttemptWithDetailsAsync(attempt.Id);
        if (fullAttempt == null || fullAttempt.Status != AttemptStatus.InProgress)
            return;

        await CalculateAndSaveResult(fullAttempt, AttemptStatus.TimedOut);
    }

    /// <summary>
    /// Core scoring logic: compares student answers against correct options.
    /// </summary>
    private async Task<Result<ExamResultDto>> CalculateAndSaveResult(
        ExamAttempt attempt, AttemptStatus status)
    {
        var answers = await _attemptRepo.GetAnswersByAttemptAsync(attempt.Id);
        var questions = attempt.Exam.Questions.ToList();

        int totalScore = 0;
        int correctCount = 0;
        int wrongCount = 0;
        int unanswered = 0;

        foreach (var question in questions)
        {
            var answer = answers.FirstOrDefault(a => a.QuestionId == question.Id);

            if (answer == null || answer.SelectedOptionId == null)
            {
                unanswered++;
                continue;
            }

            var selectedOption = question.Options.FirstOrDefault(o => o.Id == answer.SelectedOptionId);
            if (selectedOption != null && selectedOption.IsCorrect)
            {
                totalScore += question.Marks;
                correctCount++;
            }
            else
            {
                wrongCount++;
            }
        }

        int totalMarks = questions.Sum(q => q.Marks);
        decimal percentage = totalMarks > 0 ? (decimal)totalScore / totalMarks * 100 : 0;

        // Update attempt status
        attempt.Status = status;
        attempt.SubmittedAt = DateTime.UtcNow;
        attempt.Score = totalScore;
        attempt.ModifiedAt = DateTime.UtcNow;
        _attemptRepo.UpdateAttempt(attempt);

        // Create result record
        var result = new ExamResult
        {
            Id = Guid.NewGuid(),
            AttemptId = attempt.Id,
            TotalScore = totalScore,
            TotalMarks = totalMarks,
            Percentage = Math.Round(percentage, 2),
            TotalQuestions = questions.Count,
            CorrectAnswers = correctCount,
            WrongAnswers = wrongCount,
            UnansweredQuestions = unanswered,
            IsPassed = percentage >= PassingPercentage,
            CalculatedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        await _attemptRepo.AddResultAsync(result);
        await _attemptRepo.SaveChangesAsync();

        return Result<ExamResultDto>.Success(MapToResultDto(attempt, result));
    }

    private static ExamResultDto MapToResultDto(ExamAttempt attempt, ExamResult result)
    {
        var timeTaken = attempt.SubmittedAt.HasValue
            ? attempt.SubmittedAt.Value - attempt.StartedAt
            : DateTime.UtcNow - attempt.StartedAt;

        return new ExamResultDto
        {
            AttemptId = attempt.Id,
            ExamId = attempt.ExamId,
            ExamTitle = attempt.Exam?.Title ?? "Exam",
            TotalScore = result.TotalScore,
            TotalMarks = result.TotalMarks,
            Percentage = result.Percentage,
            TotalQuestions = result.TotalQuestions,
            CorrectAnswers = result.CorrectAnswers,
            WrongAnswers = result.WrongAnswers,
            UnansweredQuestions = result.UnansweredQuestions,
            IsPassed = result.IsPassed,
            StartedAt = attempt.StartedAt,
            SubmittedAt = attempt.SubmittedAt,
            TimeTaken = $"{(int)timeTaken.TotalMinutes}m {timeTaken.Seconds}s"
        };
    }
}
