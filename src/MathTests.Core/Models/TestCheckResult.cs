namespace MathTests.Core.Models;
public sealed record QuestionCheck(int Number, int? SubmittedAnswer, int CorrectAnswer, bool IsCorrect);
public sealed record TestCheckResult(Guid TestId, int Total, int Correct, int Incorrect, double Percentage, IReadOnlyList<QuestionCheck> Questions);