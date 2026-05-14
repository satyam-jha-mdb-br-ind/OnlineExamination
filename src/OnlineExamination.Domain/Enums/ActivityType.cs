namespace OnlineExamination.Domain.Enums;

/// <summary>
/// Types of suspicious activities detected during an exam.
/// WHY: Each anti-cheat detection needs a category for filtering,
/// reporting, and deciding when to auto-submit (e.g., 3 tab switches = auto-submit).
/// </summary>
public enum ActivityType
{
    TabSwitch = 0,           // Student switched to another tab/window
    CopyAttempt = 1,         // Student tried to copy text
    PasteAttempt = 2,        // Student tried to paste text
    RightClickAttempt = 3,   // Student tried to right-click
    FullscreenExit = 4,      // Student exited fullscreen mode
    WindowBlur = 5,          // Browser window lost focus
    DevToolsOpen = 6,        // Developer tools were opened
    ScreenshotAttempt = 7,   // Screenshot attempt detected
    MultipleViolations = 8   // Auto-submit triggered due to multiple violations
}
