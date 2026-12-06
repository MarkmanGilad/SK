using CourseAI;

internal static class GeminiMedia
{
    public static async Task Image(string prompt)
    {
        await new GoogleImg().GenerateImageAsync(prompt);
    }

    public static async Task Voice(string text)
    {
        var narration = text;
        await new Google_Voice().GenerateVoiceAsync(narration, $"voice-{Guid.NewGuid():N}.wav");
    }
}
