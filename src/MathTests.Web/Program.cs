using System.Collections.Concurrent;
using MathTests.Core.Generators;
using MathTests.Core.Models;
using MathTests.Core.Recognition;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IMathTestGenerator, SubtractionThreeDigitGenerator>();
builder.Services.AddSingleton<IAnswerRecognitionService, TesseractAnswerRecognitionService>();
builder.Services.AddSingleton<ConcurrentDictionary<Guid, MathTest>>();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/test-types", (IEnumerable<IMathTestGenerator> generators) =>
    generators.Select(g => new { g.Key, g.DisplayName }));

app.MapPost("/api/tests", (GenerateRequest request, IEnumerable<IMathTestGenerator> generators,
    ConcurrentDictionary<Guid, MathTest> tests) =>
{
    var generator = generators.FirstOrDefault(g => g.Key == request.Type);
    if (generator is null) return Results.BadRequest(new { message = "Neznámý typ testu." });
    try
    {
        var test = generator.Generate(new TestGenerationOptions(request.QuestionCount));
        tests[test.Id] = test;
        return Results.Ok(new
        {
            test.Id, test.Title, test.CreatedAt,
            Questions = test.Questions.Select(q => new { q.Number, q.Minuend, q.Subtrahend })
        });
    }
    catch (ArgumentOutOfRangeException ex) { return Results.BadRequest(new { message = ex.Message }); }
});

app.MapPost("/api/tests/{id:guid}/check", (Guid id, CheckRequest request,
    ConcurrentDictionary<Guid, MathTest> tests) =>
{
    if (!tests.TryGetValue(id, out var test))
        return Results.NotFound(new { message = "Test již není dostupný. Vygenerujte nový." });

    var submitted = request.Answers ?? new Dictionary<int, int?>();
    var checks = test.Questions.Select(q =>
    {
        submitted.TryGetValue(q.Number, out var answer);
        return new QuestionCheck(q.Number, answer, q.CorrectAnswer, answer == q.CorrectAnswer);
    }).ToArray();
    var correct = checks.Count(x => x.IsCorrect);
    return Results.Ok(new TestCheckResult(id, checks.Length, correct, checks.Length - correct,
        Math.Round(100d * correct / checks.Length, 1), checks));
});

app.MapPost("/api/tests/{id:guid}/recognize", async (Guid id, IFormFile? photo,
    IAnswerRecognitionService recognition, ConcurrentDictionary<Guid, MathTest> tests, CancellationToken ct) =>
{
    if (!tests.ContainsKey(id)) return Results.NotFound(new { message = "Test již není dostupný." });
    if (photo is null || photo.Length == 0) return Results.BadRequest(new { message = "Vyberte fotografii." });
    if (photo.Length > 12 * 1024 * 1024) return Results.BadRequest(new { message = "Fotografie může mít maximálně 12 MB." });
    if (!photo.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        return Results.BadRequest(new { message = "Soubor musí být obrázek." });
    await using var stream = photo.OpenReadStream();
    return Results.Ok(await recognition.RecognizeAsync(stream, Path.GetExtension(photo.FileName), ct));
}).DisableAntiforgery();

app.MapFallbackToFile("index.html");
app.Run();

record GenerateRequest(string Type = "subtraction-3-digit", int QuestionCount = 20);
record CheckRequest(Dictionary<int, int?>? Answers);