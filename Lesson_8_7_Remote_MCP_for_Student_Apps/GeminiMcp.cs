using System.Text;
using Google.GenAI;
using Google.GenAI.Types;

internal static class GeminiMcp
{
    public static async Task<string> Ask(Uri server, string tool, string question)
    {
        var client = new Client(apiKey: ModelSettings.GeminiKey);
        var remoteServer = new McpServer { Name = "activity", StreamableHttpTransport = new() { Url = server.AbsoluteUri } };
        var options = new GenerateContentConfig
        {
            Tools = [new Tool { McpServers = [remoteServer] }],
            ToolConfig = new ToolConfig { IncludeServerSideToolInvocations = true },
            SystemInstruction = new Content { Parts = [new Part { Text = $"Use {tool} to answer the question. Report a tool failure instead of guessing." }] }
        };
        var answer = await client.Models.GenerateContentAsync(ModelSettings.Gemini, question, options);
        var text = new StringBuilder();
        foreach (var part in answer.Candidates?.FirstOrDefault()?.Content?.Parts ?? [])
        {
            if (part.ToolCall != null) Console.WriteLine($"MCP: {part.ToolCall.ToolName}");
            if (part.Thought != true && part.Text != null) text.Append(part.Text);
        }
        return text.ToString();
    }
}
