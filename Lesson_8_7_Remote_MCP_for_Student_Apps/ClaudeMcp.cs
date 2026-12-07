using System.Text;
using Anthropic;
using Anthropic.Models.Beta.Messages;

internal static class ClaudeMcp
{
    public static async Task<string> Ask(Uri server, string tool, string question)
    {
        var client = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };
        var response = await client.Beta.Messages.Create(new MessageCreateParams
        {
            Model = ModelSettings.Claude,
            MaxTokens = 1500,
            Betas = ["mcp-client-2025-11-20"],
            System = "Use the supplied MCP tool. Report a tool failure instead of guessing.",
            Messages = [new BetaUserMessageParam { Content = question }],
            McpServers = [new BetaRequestMcpServerUrlDefinition { Name = "activity", Url = server.AbsoluteUri }],
            Tools = [new BetaMcpToolset {
                McpServerName = "activity",
                DefaultConfig = new() { Enabled = false },
                Configs = new Dictionary<string, BetaMcpToolConfig> { [tool] = new() { Enabled = true } }
            }]
        });
        var text = new StringBuilder();
        foreach (var part in response.Content)
        {
            if (part.TryPickMcpToolUse(out var call)) Console.WriteLine($"MCP: {call.ServerName} / {call.Name}");
            if (part.TryPickText(out var block)) text.Append(block.Text);
        }
        return text.ToString();
    }
}
