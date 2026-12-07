using Anthropic;
using Microsoft.Extensions.AI;

internal static class ClaudeTools
{
    public static async Task Run()
    {
        var clock = new DateTimeTools();
        // Keep the clock tools and add a web search tool.
        var search = new TavilySearch();
        var options = new ChatOptions
        {
            Tools =
            [
                AIFunctionFactory.Create(clock.GetDate),
                AIFunctionFactory.Create(clock.GetTime),
                AIFunctionFactory.Create(search.Search, "SearchWeb")
            ]
        };
        // Register the tools with the model and keep the conversation between questions.
        options.Instructions = "Use the available tools when the question requires them.";
        var client = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };
        using var chat = new FunctionInvokingChatClient(client.AsIChatClient(ModelSettings.Claude));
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
