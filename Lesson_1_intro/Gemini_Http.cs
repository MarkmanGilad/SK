using System.Net.Http.Json;
using System.Text;

internal static class Gemini_Http
{
    public static async Task<string> Call(string question)
    {
        // The API key identifies the account making the request.
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("x-goog-api-key", ModelSettings.GeminiKey);
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{ModelSettings.Gemini}:generateContent";
        var request = new { contents = new[] { new { parts = new[] { new { text = question } } } } };

        // Send the question as JSON, then read the text from the response.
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
