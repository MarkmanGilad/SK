using CourseAI;
using Microsoft.Extensions.AI;

internal static class ClaudeTools
{
    public static async Task Run(string[] args)
    {
        if (args.Contains("--one-step")) { await new Tools1_GPT().Run(); return; }
        if (args.Contains("--multi-step")) { await new Tools2_GPT().Run(); return; }
        var clock = new DateTimeTools();
        var options = new ChatOptions
        {
            Tools =
            [
                AIFunctionFactory.Create(clock.GetDate),
                AIFunctionFactory.Create(clock.GetTime)
            ]
        };
        var chat = new ClaudeChat("Use the available tools when the question requires them.", options: options);
        await chat.RunConsole();
    }
}
