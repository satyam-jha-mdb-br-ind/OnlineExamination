namespace OnlineExamination.Application.Common;

/// <summary>
/// A generic wrapper for service method returns.
/// WHY: Instead of throwing exceptions for expected failures (e.g., "Exam not found"),
/// services return Result<T> which carries either the data or an error message.
/// This makes error handling explicit and avoids try-catch abuse.
/// 
/// Usage:
///   return Result<ExamDto>.Success(examDto);
///   return Result<ExamDto>.Failure("Exam not found");
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }

    public static Result<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public static Result<T> Failure(string error) => new() { IsSuccess = false, Error = error };
}

/// <summary>
/// Non-generic Result for operations that don't return data.
/// Usage:
///   return Result.Success();
///   return Result.Failure("Something went wrong");
/// </summary>
public class Result
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }

    public static Result Success() => new() { IsSuccess = true };
    public static Result Failure(string error) => new() { IsSuccess = false, Error = error };
}
