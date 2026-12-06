using Google.GenAI;
using CourseAI;

internal static class Gemini_SDK
{
    public static async Task<string> Call(string question)
    {
        var client = new Client(apiKey: CourseModels.GeminiKey);
        var answer = await client.Models.GenerateContentAsync(CourseModels.Gemini, question);
        return answer.Text ?? "";
    }
}
