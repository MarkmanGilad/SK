using Anthropic;
using Anthropic.Models.Beta.Messages;
using CourseAI;

internal static class ClaudeMcp
{
    public static async Task Ask(Uri server, string tool, string question)
    {
        var client = new AnthropicClient { ApiKey = CourseModels.ClaudeKey };
        var response = await client.Beta.Messages.Create(new MessageCreateParams
        {
            Model = CourseModels.Claude,
            MaxTokens = 1500,
            Betas = ["mcp-client-2025-11-20"],
            System = "Search the supplied documentation. Answer in the user's language and include the source link.",
            Messages = [new BetaUserMessageParam { Content = question }],
            McpServers = [new BetaRequestMcpServerUrlDefinition { Name = "docs", Url = server.AbsoluteUri }],
            Tools = [new BetaMcpToolset {
                McpServerName = "docs",
                DefaultConfig = new() { Enabled = false },
                Configs = new Dictionary<string, BetaMcpToolConfig> { [tool] = new() { Enabled = true } }
            }]
        });
        foreach (var part in response.Content)
        {
            if (part.TryPickMcpToolUse(out var call)) Console.WriteLine($"MCP: {call.ServerName} / {call.Name}");
            if (part.TryPickText(out var text)) Console.WriteLine(text.Text);
        }
    }
}
