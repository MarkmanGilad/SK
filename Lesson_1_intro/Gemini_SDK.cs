using Google.GenAI;

internal static class Gemini_SDK
{
    public static async Task<string> Call(string question)
    {
        // Create the SDK client with this provider's API key.
        var client = new Client(apiKey: ModelSettings.GeminiKey);

        // Send one question to the model.
        var answer = await client.Models.GenerateContentAsync(ModelSettings.Gemini, question);
        return answer.Text ?? "";
    }
}
