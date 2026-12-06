using CourseAI;
using Microsoft.Extensions.AI;

internal static class ClaudeTools
{
    public static async Task Run(string[] args)
    {
        var options = new ChatOptions
        {
            Tools =
            [
                new HostedWebSearchTool()
            ]
        };
        var chat = new ClaudeChat("Use the available tools when the question requires them.", options: options);
        await chat.RunConsole();
    }
}
