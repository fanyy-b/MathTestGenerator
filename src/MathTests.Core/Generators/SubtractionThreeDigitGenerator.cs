using MathTests.Core.Models;
namespace MathTests.Core.Generators;
/// <summary>Subtracts two three-digit numbers; the result is never negative.</summary>
public sealed class SubtractionThreeDigitGenerator(Random? random = null) : IMathTestGenerator
{
    private readonly Random _random = random ?? Random.Shared;
    public string Key => "subtraction-3-digit";
    public string DisplayName => "Odčítání trojciferných čísel";

    public MathTest Generate(TestGenerationOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (options.QuestionCount is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(options), "Počet příkladů musí být v rozsahu 1 až 100.");

        var questions = new List<MathQuestion>(options.QuestionCount);
        var used = new HashSet<(int Minuend, int Subtrahend)>();
        while (questions.Count < options.QuestionCount)
        {
            var a = _random.Next(100, 1000);
            var b = _random.Next(100, a + 1);
            if (used.Add((a, b)))
                questions.Add(new MathQuestion(questions.Count + 1, a, b));
        }

        return new MathTest(Guid.NewGuid(), DisplayName, DateTimeOffset.UtcNow, questions);
    }
}