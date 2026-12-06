using Anthropic;
using Microsoft.Extensions.AI;
using System.Text.Json;

internal class ClaudeChat
{
    private readonly IChatClient client;
    private readonly List<ChatMessage> history = new();
    private readonly string? instructions;

    public ClaudeChat(string? instructions = null)
    {
        var claude = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };
        client = claude.AsIChatClient(ModelSettings.Claude);
        this.instructions = instructions;
    }

    public async Task<string> Call(string question, string? schema)
    {
        // Only the structured version sends a JSON schema.
        var options = new ChatOptions { Instructions = instructions };
        if (schema != null)
        {
            using var document = JsonDocument.Parse(schema);
            options.ResponseFormat = ChatResponseFormat.ForJsonSchema(document.RootElement.Clone(), "answer");
        }

        history.Add(new ChatMessage(ChatRole.User, question));
        var answer = await client.GetResponseAsync(history, options);
        history.AddMessages(answer);
        return answer.Text;
    }
}
