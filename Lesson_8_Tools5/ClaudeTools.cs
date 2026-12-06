using Anthropic;
using Microsoft.Extensions.AI;

internal static class ClaudeTools
{
    public static async Task Run()
    {
        var clock = new DateTimeTools();
        var search = new TavilySearch();
        var database = new SQLTools();
        string RunSql(string sql, bool changesData)
        {
            Console.WriteLine(sql);
            Console.Write("Run this SQL on the course database? [y/N] ");
            if (!string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase)) return "Execution declined.";
            return changesData ? database.ExecuteNonQuery(sql).ToString() : database.RetrieveTable(sql);
        }
        async Task<string> DrawPlot(string description)
        {
            var png = await ClaudeFiles.DrawPng(description);
            var file = Path.GetFullPath(Path.Combine("Plots", $"claude-{Guid.NewGuid():N}.png"));
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            await File.WriteAllBytesAsync(file, png);
            return file;
        }
        var options = new ChatOptions
        {
            Tools =
            [
                AIFunctionFactory.Create(clock.GetDate),
                AIFunctionFactory.Create(clock.GetTime),
                AIFunctionFactory.Create(search.Search, "SearchWeb"),
                AIFunctionFactory.Create(database.GetSchema),
                AIFunctionFactory.Create(RunSql, "RunSql"),
                new HostedWebSearchTool(),
                AIFunctionFactory.Create(DrawPlot, "DrawPlotOrIllustration")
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
