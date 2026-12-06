using Microsoft.Extensions.AI;

public sealed class FormConversation(IChatClient chat, string modelName) : IDisposable
{
    private readonly List<ChatMessage> history = new();
    public string Name => modelName;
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
}
