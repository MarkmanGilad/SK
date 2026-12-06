using Microsoft.Extensions.AI;

public sealed class FormConversation(IChatClient chat, string modelName) : IDisposable
{
    private readonly List<ChatMessage> history = new();
    public string Name => modelName;
    public void Clear() => history.Clear();
    public void Dispose() => chat.Dispose();

    public async IAsyncEnumerable<string> Stream(string question, string instructions)
    {
        var user = new ChatMessage(ChatRole.User, question);
        var options = new ChatOptions { Instructions = instructions };
        var updates = new List<ChatResponseUpdate>();
        await foreach (var update in chat.GetStreamingResponseAsync([.. history, user], options))
        {
            updates.Add(update);
            yield return update.Text;
        }
        history.Add(user);
        history.AddMessages(updates.ToChatResponse());
    }
}
