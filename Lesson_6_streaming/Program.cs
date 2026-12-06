using CourseAI;

Console.Write("System prompt >> ");
string systemPrompt = Console.ReadLine() ?? "";

switch (CourseModels.Provider)
{
    case "claude": await ClaudeExample.Run(systemPrompt); break;
    case "gpt": await GptExample.Run(systemPrompt); break;
    default: await GeminiExample.Run(systemPrompt); break;
}
