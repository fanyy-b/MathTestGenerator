using MathTests.Core.Generators;
using MathTests.Core.Models;
namespace MathTests.Tests;

public class SubtractionThreeDigitGeneratorTests
{
    [Fact]
    public void GeneratesRequestedNumberOfQuestions()
    {
        var test = new SubtractionThreeDigitGenerator(new Random(123)).Generate(new TestGenerationOptions(25));
        Assert.Equal(25, test.Questions.Count);
    }

    [Fact]
    public void OperandsHaveThreeDigitsAndResultIsNonNegative()
    {
        var test = new SubtractionThreeDigitGenerator(new Random(42)).Generate(new TestGenerationOptions(100));
        Assert.All(test.Questions, q =>
        {
            Assert.InRange(q.Minuend, 100, 999);
            Assert.InRange(q.Subtrahend, 100, 999);
            Assert.True(q.CorrectAnswer >= 0);
        });
    }

    [Fact]
    public void ExpressionsAreUniqueWithinTest()
    {
        var test = new SubtractionThreeDigitGenerator(new Random(7)).Generate(new TestGenerationOptions(100));
        Assert.Equal(test.Questions.Count,
            test.Questions.Select(q => (q.Minuend, q.Subtrahend)).Distinct().Count());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void RejectsQuestionCountOutsideRange(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new SubtractionThreeDigitGenerator().Generate(new TestGenerationOptions(count)));
    }
}