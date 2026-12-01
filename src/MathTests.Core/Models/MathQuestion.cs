namespace MathTests.Core.Models;
public sealed record MathQuestion(int Number, int Minuend, int Subtrahend)
{
    public int CorrectAnswer => Minuend - Subtrahend;
}