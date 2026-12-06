using CourseAI;
using Microsoft.Extensions.AI;

internal static class GeminiRag
{
    public static async Task Run()
    {
        var index = new PineconeClient();
        async Task<string> Search(string question) => string.Join("\n\n", await index.Search(question, 4));
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(Search, "PineconeSearch")] };
        options.Instructions = "Use PineconeSearch before answering. Answer only from the retrieved documents.";
        using var client = new GeminiProvider().CreateChat();
        using var agent = new FunctionInvokingChatClient(client);
        var history = new List<ChatMessage>();
        while (true)
        {
            Console.Write("You: ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question) || question.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;
            history.Add(new ChatMessage(ChatRole.User, question));
            var answer = await agent.GetResponseAsync(history, options);
            history.AddMessages(answer);
            Console.WriteLine(answer.Text);
        }
    }
}
