using Anthropic;
using Microsoft.Extensions.AI;

internal static class ClaudeTools
{
    public static async Task Run()
    {
        var options = new ChatOptions
        {
            Tools =
            [
                new HostedWebSearchTool()
            ]
        };
        // Register the tools with the model and keep the conversation between questions.
        options.Instructions = "Use the available tools when the question requires them.";
        var client = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };
        using var chat = client.AsIChatClient(ModelSettings.Claude);
        var history = new List<ChatMessage>();
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question) || question.Equals("quit", StringComparison.OrdinalIgnoreCase)) return;

            history.Add(new ChatMessage(ChatRole.User, question));
            var answer = await chat.GetResponseAsync(history, options);
            history.AddMessages(answer);
            Console.WriteLine(answer.Text);
        }
    }
}
