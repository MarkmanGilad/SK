using CourseAI;
using Google.GenAI;

internal static class GeminiTokens
{
    public static async Task Run(string text)
    {
        var client = new Client(apiKey: CourseModels.GeminiKey);
        var count = await client.Models.CountTokensAsync(CourseModels.Gemini, text);
        Console.WriteLine($"Input tokens: {count.TotalTokens}");
    }
}
