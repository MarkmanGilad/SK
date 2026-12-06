using Microsoft.Extensions.AI;

namespace CourseAI;

public sealed class FormConversation(CourseProvider provider) : IDisposable
{
    private readonly IChatClient chat = provider.CreateChat();
    private readonly List<ChatMessage> history = new();
    public string Name => provider.Name;
    public void Clear() => history.Clear();
    public void Dispose() => chat.Dispose();

    public async Task<string> Ask(string question)
    {
        var user = new ChatMessage(ChatRole.User, question);
        var reply = await chat.GetResponseAsync([.. history, user]);
        history.Add(user);
        history.AddMessages(reply);
        return reply.Text;
    }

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
