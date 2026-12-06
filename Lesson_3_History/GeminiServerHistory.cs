using CourseAI;
using System.Net.Http.Json;

internal static class GeminiServerHistory
{
    private record Answer(string Id, Step[] Steps);
    private record Step(string Type, Part[]? Content);
    private record Part(string Type, string? Text);

    public static async Task Run()
    {
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("x-goog-api-key", CourseModels.GeminiKey);
        const string url = "https://generativelanguage.googleapis.com/v1beta/interactions";
        string? previousId = null;
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;

            var request = new Dictionary<string, string> { ["model"] = CourseModels.Gemini, ["input"] = question };
            if (previousId != null) request["previous_interaction_id"] = previousId;

            using var response = await client.PostAsJsonAsync(url, request);
            response.EnsureSuccessStatusCode();
            var answer = await response.Content.ReadFromJsonAsync<Answer>();
            previousId = answer!.Id;
            var lastReply = answer.Steps.Last(step => step.Type == "model_output");
            foreach (var part in lastReply.Content!)
                if (part.Type == "text") Console.WriteLine(part.Text);
        }
    }
}
