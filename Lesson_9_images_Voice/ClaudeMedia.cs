using CourseAI;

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
        var narration = await new ClaudeProvider().PrepareNarration(text);
        await new Google_Voice().GenerateVoiceAsync(narration, $"voice-{Guid.NewGuid():N}.wav");
    }
}
