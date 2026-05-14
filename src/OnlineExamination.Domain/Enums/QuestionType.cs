namespace OnlineExamination.Domain.Enums;

/// <summary>
/// Types of questions supported.
/// WHY: Starting with MCQ only, but designing for extensibility.
/// Later we can add TrueFalse, FillInBlank, Essay, etc.
/// </summary>
public enum QuestionType
{
    MultipleChoice = 0,
    TrueFalse = 1,        // Future
    FillInTheBlank = 2,   // Future
    Essay = 3,            // Future
    Coding = 4            // Code submission questions
}
