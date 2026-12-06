using Anthropic;
using Microsoft.Extensions.AI;
using CourseAI;

internal static class ClaudeExample
{
    public static async Task Run(string systemPrompt)
    {
        var client = new AnthropicClient { ApiKey = CourseModels.ClaudeKey };
        var chat = client.AsIChatClient(CourseModels.Claude);
        var history = new List<ChatMessage>();
        var options = new ChatOptions { Instructions = systemPrompt, MaxOutputTokens = 512 };
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;

            history.Add(new ChatMessage(ChatRole.User, question));
            var answer = await chat.GetResponseAsync(history, options);
            Console.WriteLine(answer.Text);
            history.Add(new ChatMessage(ChatRole.Assistant, answer.Text));
        }
    }
}
