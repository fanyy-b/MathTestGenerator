namespace MathTests.Core.Models;
public sealed record MathTest(Guid Id, string Title, DateTimeOffset CreatedAt, IReadOnlyList<MathQuestion> Questions);