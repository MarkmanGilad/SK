using Anthropic;
using Microsoft.Extensions.AI;

internal static class ClaudeRag
{
    public static async Task Run()
    {
        var index = new PineconeClient();
        async Task<string> Search(string question) => string.Join("\n\n", await index.Search(question, 4));
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(Search, "PineconeSearch")] };
        // Register the tools with the model and keep the conversation between questions.
        options.Instructions = "Use PineconeSearch before answering. Answer only from the retrieved documents.";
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
