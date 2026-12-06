using Anthropic;
using Anthropic.Models.Messages;
using CourseAI;
using System.Net.Http.Json;
using System.Text.Json;

namespace Lesson_1_intro;

internal static class ClaudeIntro
{
    public static async Task<string> Http(string prompt)
    {
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Add("x-api-key", CourseModels.ClaudeKey);
        http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        var body = new { model = CourseModels.Claude, max_tokens = 1024, messages = new[] { new { role = "user", content = prompt } } };
        using var response = await http.PostAsJsonAsync("https://api.anthropic.com/v1/messages", body);
        response.EnsureSuccessStatusCode();
        using var json = await response.Content.ReadFromJsonAsync<JsonDocument>();
        return string.Concat(json!.RootElement.GetProperty("content").EnumerateArray()
            .Where(block => block.GetProperty("type").GetString() == "text").Select(block => block.GetProperty("text").GetString()));
    }

    public static async Task CountTokens()
    {
        var client = new AnthropicClient { ApiKey = CourseModels.ClaudeKey };
        Console.Write("Text to count >> ");
        var prompt = Console.ReadLine() ?? "";
        var usage = await client.Messages.CountTokens(new MessageCountTokensParams {
            Model = CourseModels.Claude,
            Messages = [new UserMessageParam { Content = prompt }]
        });
        Console.WriteLine($"Claude input tokens (including message formatting): {usage.InputTokens}");
    }
}
