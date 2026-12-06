using Anthropic;
using Anthropic.Models.Messages;

internal static class ClaudeTokens
{
    public static async Task Run(string text)
    {
        var client = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };
        var count = await client.Messages.CountTokens(new MessageCountTokensParams
        {
            Model = ModelSettings.Claude,
            Messages = [new UserMessageParam { Content = text }]
        });
        Console.WriteLine($"Input tokens: {count.InputTokens}");
    }
}
