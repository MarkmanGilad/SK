using Anthropic;
using Microsoft.Extensions.AI;

namespace CourseAI;

public sealed class ClaudeChat
{
    private readonly IChatClient client;
    private readonly List<ChatMessage> history = [];
    private readonly ChatOptions options;

    public ClaudeChat(string? instructions = null, ChatOptions? options = null)
    {
        var anthropic = new AnthropicClient { ApiKey = CourseModels.ClaudeKey };
        client = anthropic.AsIChatClient(CourseModels.Claude);
        if (options?.Tools?.Any(tool => tool is AIFunction) == true)
            client = new FunctionInvokingChatClient(client);
        this.options = options ?? new ChatOptions();
        this.options.Instructions = instructions;
    }

    public void ClearHistory() => history.Clear();

    public Task<string> Call(string prompt) => Call(new ChatMessage(ChatRole.User, prompt));

    public async Task<string> Call(string prompt, string? schema)
    {
        using var document = schema is null ? null : System.Text.Json.JsonDocument.Parse(schema);
        var request = options.Clone();
        if (document is not null)
            request.ResponseFormat = ChatResponseFormat.ForJsonSchema(document.RootElement.Clone(), "answer");
        return await GetReply(new ChatMessage(ChatRole.User, prompt), request);
    }

    public Task<string> Call(ChatMessage message) => GetReply(message, options);

    private async Task<string> GetReply(ChatMessage message, ChatOptions request)
    {
        var reply = await client.GetResponseAsync([.. history, message], request);
        history.Add(message);
        history.AddMessages(reply);
        return reply.Text;
    }

    public async IAsyncEnumerable<string> CallStream(string prompt)
    {
        var message = new ChatMessage(ChatRole.User, prompt);
        var updates = new List<ChatResponseUpdate>();
        await foreach (var update in client.GetStreamingResponseAsync([.. history, message], options))
        {
            updates.Add(update);
            if (update.Text.Length > 0) yield return update.Text;
        }
        history.Add(message);
        history.AddMessages(updates.ToChatResponse());
    }

    public async Task RunConsole()
    {
        while (true)
        {
            Console.Write("You >> ");
            var prompt = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(prompt) || prompt.Equals("quit", StringComparison.OrdinalIgnoreCase)) return;
            Console.WriteLine(await Call(prompt));
        }
    }
}
