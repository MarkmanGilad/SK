using CourseAI;
using Google.GenAI;
using Google.GenAI.Types;

internal static class GeminiMcp
{
    public static async Task Ask(Uri server, string tool, string question)
    {
        var client = new Client(apiKey: CourseModels.GeminiKey);
        var docs = new McpServer { Name = "docs", StreamableHttpTransport = new() { Url = server.AbsoluteUri } };
        var options = new GenerateContentConfig
        {
            Tools = [new Tool { McpServers = [docs] }],
            ToolConfig = new ToolConfig { IncludeServerSideToolInvocations = true },
            SystemInstruction = new Content { Parts = [new Part { Text = $"Use {tool} to search the documentation and include the source link." }] }
        };
        var answer = await client.Models.GenerateContentAsync(CourseModels.Gemini, question, options);
        foreach (var part in answer.Candidates?.FirstOrDefault()?.Content?.Parts ?? [])
        {
            if (part.ToolCall != null) Console.WriteLine($"MCP: {part.ToolCall.ToolName}");
            if (part.Thought != true && part.Text != null) Console.WriteLine(part.Text);
        }
    }
}
