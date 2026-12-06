using Microsoft.Extensions.AI;

namespace CourseAI;

public abstract class CourseProvider
{
    public abstract string Name { get; }
    public abstract IChatClient CreateChat();
    public abstract Task<(byte[] Bytes, string Extension)> Draw(string prompt, string size, string quality);

    public virtual async Task<string> PrepareNarration(string text)
    {
        using var chat = CreateChat();
        var options = new ChatOptions { Instructions = "Prepare this text to read aloud. Preserve its language and meaning. Return only the narration." };
        return (await chat.GetResponseAsync(text, options)).Text;
    }
}
