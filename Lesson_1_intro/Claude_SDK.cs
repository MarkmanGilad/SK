using Anthropic;
using Anthropic.Models.Messages;
using System.Text;

internal static class Claude_SDK
{
    public static async Task<string> Call(string question)
    {
        // Create the SDK client with this provider's API key.
        var client = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };

        // Send one question to the model.
        var answer = await client.Messages.Create(new MessageCreateParams
        {
            Model = ModelSettings.Claude,
            MaxTokens = 1024,
            Messages = [new UserMessageParam { Content = question }]
        });
        var text = new StringBuilder();
        foreach (var block in answer.Content)
            if (block.TryPickText(out var part)) text.Append(part.Text);
        return text.ToString();
    }
}
