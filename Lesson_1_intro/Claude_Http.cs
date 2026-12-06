using System.Net.Http.Json;
using System.Text;

internal static class Claude_Http
{
    public static async Task<string> Call(string question)
    {
        // The API key identifies the account making the request.
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("x-api-key", ModelSettings.ClaudeKey);
        client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        var url = "https://api.anthropic.com/v1/messages";
        var request = new
        {
            model = ModelSettings.Claude,
            max_tokens = 1024,
            messages = new[] { new { role = "user", content = question } }
        };

        // Send the question as JSON, then read the text from the response.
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
