Console.Write("System prompt >> ");
string systemPrompt = Console.ReadLine() ?? "";

await GptExample.Run(systemPrompt);
// await GeminiExample.Run(systemPrompt);
// await ClaudeExample.Run(systemPrompt);
