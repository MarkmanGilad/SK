using CourseAI;
using Microsoft.Extensions.AI;

internal static class ClaudeRag
{
    public static async Task Run()
    {
        var index = new PineconeClient();
        async Task<string> Search(string question) => string.Join("\n\n", await index.Search(question, 4));
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(Search, "PineconeSearch")] };
        var chat = new ClaudeChat("Use PineconeSearch before answering. Answer only from the retrieved documents.", options: options);
        await chat.RunConsole();
    }
}
