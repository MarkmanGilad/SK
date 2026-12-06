using CourseAI;

internal static class GptMedia
{
    public static async Task Image(string prompt)
    {
        await new OpenAI_Img().GenerateImageAsync(prompt);
    }

    public static async Task Voice(string text)
    {
        var narration = await new GptProvider().PrepareNarration(text);
        await new Google_Voice().GenerateVoiceAsync(narration, $"voice-{Guid.NewGuid():N}.wav");
    }
}
