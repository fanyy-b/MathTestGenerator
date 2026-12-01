namespace MathTests.Core.Recognition;
public sealed record RecognizedAnswer(int QuestionNumber, int? Answer, string RawText);
public sealed record RecognitionResult(bool Available, string Message, IReadOnlyList<RecognizedAnswer> Answers);

/// <summary>Pluggable interface for local OCR; implementations must not upload images to cloud services.</summary>
public interface IAnswerRecognitionService
{
    Task<RecognitionResult> RecognizeAsync(Stream image, string fileName, CancellationToken cancellationToken = default);
}