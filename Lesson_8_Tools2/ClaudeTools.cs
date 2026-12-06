using CourseAI;
using Microsoft.Extensions.AI;

internal static class ClaudeTools
{
    public static async Task Run(string[] args)
    {
        var clock = new DateTimeTools();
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
        var chat = new ClaudeChat("Use the available tools when the question requires them.", options: options);
        await chat.RunConsole();
    }
}
