using CourseAI;
using System.Net.Http.Json;
using System.Text;

internal static class Gemini_Http
{
    public static async Task<string> Call(string question)
    {
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("x-goog-api-key", CourseModels.GeminiKey);
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{CourseModels.Gemini}:generateContent";
        var request = new { contents = new[] { new { parts = new[] { new { text = question } } } } };

        using var response = await client.PostAsJsonAsync(url, request);
        response.EnsureSuccessStatusCode();
        var answer = await response.Content.ReadFromJsonAsync<Answer>();

        var text = new StringBuilder();
        foreach (var part in answer!.Candidates[0].Content.Parts)
            if (part.Thought != true) text.Append(part.Text);
        return text.ToString();
    }

    private record Answer(Candidate[] Candidates);
    private record Candidate(Content Content);
    private record Content(Part[] Parts);
    private record Part(string? Text, bool? Thought);
}
