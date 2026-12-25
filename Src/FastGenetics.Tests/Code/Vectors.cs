using System.Text.Json;
using System.Text.Json.Serialization;

namespace Genbox.FastGenetics.Tests.Code;

// Reads the expected values in the Resources folder. Its README names the source of each file.
internal static class Vectors
{
    private static readonly JsonSerializerOptions _options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals };

    internal static T Load<T>(string file)
    {
        using Stream stream = typeof(Vectors).Assembly.GetManifestResourceStream("Vectors." + file) ?? throw new FileNotFoundException("Missing vectors.", file);
        return JsonSerializer.Deserialize<T>(stream, _options)!;
    }

    // Compares with a relative tolerance, which also holds for tiny and huge values.
    internal static bool Near(double expected, double actual, double tolerance = 1e-12) => expected.CompareTo(actual) == 0 || Math.Abs(expected - actual) <= tolerance * Math.Max(Math.Abs(expected), Math.Abs(actual));
}