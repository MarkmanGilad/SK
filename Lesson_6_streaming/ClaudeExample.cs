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
        var options = new ChatOptions { Instructions = systemPrompt };
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;

            history.Add(new ChatMessage(ChatRole.User, question));
            var answer = new System.Text.StringBuilder();
            await foreach (var update in chat.GetStreamingResponseAsync(history, options))
            {
                Console.Write(update.Text);
                answer.Append(update.Text);
            }
            Console.WriteLine();
            history.Add(new ChatMessage(ChatRole.Assistant, answer.ToString()));
        }
    }
}
