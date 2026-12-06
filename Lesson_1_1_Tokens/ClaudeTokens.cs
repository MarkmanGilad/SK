using CourseAI;
using Anthropic;
using Anthropic.Models.Messages;

internal static class ClaudeTokens
{
    public static async Task Run(string text)
    {
        var client = new AnthropicClient { ApiKey = CourseModels.ClaudeKey };
        var count = await client.Messages.CountTokens(new MessageCountTokensParams
        {
            Model = CourseModels.Claude,
            Messages = [new UserMessageParam { Content = text }]
        });
        Console.WriteLine($"Input tokens: {count.InputTokens}");
    }
}
