using Google.GenAI;

internal static class GeminiTokens
{
    public static async Task Run(string text)
    {
        var client = new Client(apiKey: ModelSettings.GeminiKey);
        var count = await client.Models.CountTokensAsync(ModelSettings.Gemini, text);
        Console.WriteLine($"Input tokens: {count.TotalTokens}");
    }
}
