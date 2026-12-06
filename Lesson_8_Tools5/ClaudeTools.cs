using CourseAI;
using Microsoft.Extensions.AI;

internal static class ClaudeTools
{
    public static async Task Run(string[] args)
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
        var chat = new ClaudeChat("Use the available tools when the question requires them.", options: options);
        await chat.RunConsole();
    }
}
