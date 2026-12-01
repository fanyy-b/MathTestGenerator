using MathTests.Core.Models;
namespace MathTests.Core.Generators;
/// <summary>Contract implemented by each exercise type or difficulty.</summary>
public interface IMathTestGenerator
{
    string Key { get; }
    string DisplayName { get; }
    MathTest Generate(TestGenerationOptions options);
}