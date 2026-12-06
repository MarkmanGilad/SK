using Anthropic;
using Anthropic.Models.Messages;
using CourseAI;
using System.Text;

internal static class Claude_SDK
{
    public static async Task<string> Call(string question)
    {
        var client = new AnthropicClient { ApiKey = CourseModels.ClaudeKey };
        var answer = await client.Messages.Create(new MessageCreateParams
        {
            Model = CourseModels.Claude,
            MaxTokens = 1024,
            Messages = [new UserMessageParam { Content = question }]
        });
        var text = new StringBuilder();
        foreach (var block in answer.Content)
            if (block.TryPickText(out var part)) text.Append(part.Text);
        return text.ToString();
    }
}
