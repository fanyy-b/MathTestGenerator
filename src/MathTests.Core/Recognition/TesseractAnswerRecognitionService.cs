using System.Diagnostics;
using System.Text.RegularExpressions;
namespace MathTests.Core.Recognition;

/// <summary>Optional local OCR adapter. Requires the Tesseract executable on PATH.</summary>
public sealed class TesseractAnswerRecognitionService : IAnswerRecognitionService
{
    private static readonly Regex Pattern = new(@"^\s*(\d{1,2})\s*[.)]?\s*(?:(?:\d{3}\s*[−-]\s*\d{3}\s*=\s*))?(\d{1,4})\s*$", RegexOptions.Compiled);

    public async Task<RecognitionResult> RecognizeAsync(Stream image, string fileName, CancellationToken cancellationToken = default)
    {
        var executable = OperatingSystem.IsWindows() ? "tesseract.exe" : "tesseract";
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension) || extension.Length > 10) extension = ".img";
        var path = Path.Combine(Path.GetTempPath(), $"mathtest-{Guid.NewGuid():N}{extension}");
        try
        {
            await using (var output = File.Create(path))
                await image.CopyToAsync(output, cancellationToken);

            var start = new ProcessStartInfo(executable)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            start.ArgumentList.Add(path);
            start.ArgumentList.Add("stdout");
            start.ArgumentList.Add("-l");
            start.ArgumentList.Add("eng");

            using var process = Process.Start(start);
            if (process is null) return new(false, "Tesseract OCR se nepodařilo spustit.", []);
            var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
            var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
            var text = await outputTask;
            var error = await errorTask;
            if (process.ExitCode != 0) return new(false, $"Tesseract skončil s chybou: {error}", []);

            var answers = new List<RecognizedAnswer>();
            foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var match = Pattern.Match(line);
                if (match.Success &&
                    int.TryParse(match.Groups[1].Value, out var number) &&
                    int.TryParse(match.Groups[2].Value, out var answer))
                    answers.Add(new(number, answer, line.Trim()));
            }

            return new(true,
                answers.Count == 0
                    ? "OCR text načetlo, ale odpovědi se nepodařilo bezpečně přiřadit. Zadejte je ručně."
                    : "OCR dokončeno. Před vyhodnocením prosím rozpoznané odpovědi ověřte.",
                answers);
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return new(false, "Lokální OCR není nainstalováno. Nainstalujte Tesseract nebo zadejte odpovědi ručně.", []);
        }
        finally
        {
            try { File.Delete(path); } catch { /* best-effort cleanup */ }
        }
    }
}