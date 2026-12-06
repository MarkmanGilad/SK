using Anthropic;
using Microsoft.Extensions.AI;

internal static class ClaudeMedia
{
    public static async Task Image(string prompt)
    {
        var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Img"));
        var file = Path.Combine(folder.FullName, $"claude-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(file, await ClaudeFiles.DrawPng(prompt));
        Console.WriteLine(file);
    }

    public static async Task Voice(string text)
    {
        // Prepare the script with Claude; Google TTS reads it aloud.
        using var chat = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey }.AsIChatClient(ModelSettings.Claude);
        var options = new ChatOptions { Instructions = "Prepare this text to read aloud. Preserve its language and meaning. Return only the narration." };
        var narration = (await chat.GetResponseAsync(text, options)).Text;
        await new Google_Voice().GenerateVoiceAsync(narration, $"voice-{Guid.NewGuid():N}.wav");
    }
}
