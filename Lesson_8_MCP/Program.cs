var server = new Uri("https://developers.openai.com/mcp");
const string toolName = "search_openai_docs";
Console.WriteLine("Enter a question, or press Enter for the example:");
var question = Console.ReadLine();
if (string.IsNullOrWhiteSpace(question))
    question = "How do I stream a Responses API answer in C#?";

// Choose one model to search the same documentation server.
await GptMcp.Ask(server, toolName, question);
// await GeminiMcp.Ask(server, toolName, question);
// await ClaudeMcp.Ask(server, toolName, question);
