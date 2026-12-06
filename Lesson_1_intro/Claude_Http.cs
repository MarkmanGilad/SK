using CourseAI;
using System.Net.Http.Json;
using System.Text;

internal static class Claude_Http
{
    public static async Task<string> Call(string question)
    {
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("x-api-key", CourseModels.ClaudeKey);
        client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        var url = "https://api.anthropic.com/v1/messages";
        var request = new
        {
            model = CourseModels.Claude,
            max_tokens = 1024,
            messages = new[] { new { role = "user", content = question } }
        };

        using var response = await client.PostAsJsonAsync(url, request);
        response.EnsureSuccessStatusCode();
        var answer = await response.Content.ReadFromJsonAsync<Answer>();

        var text = new StringBuilder();
        foreach (var part in answer!.Content)
            if (part.Type == "text") text.Append(part.Text);
        return text.ToString();
    }

    private record Answer(Part[] Content);
    private record Part(string Type, string? Text);
}
