namespace OnlineExamination.Application.Interfaces;

/// <summary>
/// Provides information about the currently logged-in user.
/// WHY: Services need to know WHO is performing an action (e.g., which teacher is creating an exam).
/// But services shouldn't access HttpContext directly — that's an infrastructure concern.
/// Infrastructure implements this by reading from HttpContext.User.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// The ID of the currently authenticated user (from Identity).
    /// </summary>
    string? UserId { get; }

    /// <summary>
    /// The username/email of the current user.
    /// </summary>
    string? UserName { get; }

    /// <summary>
    /// Whether the user is in a specific role.
    /// </summary>
    bool IsInRole(string role);
}
