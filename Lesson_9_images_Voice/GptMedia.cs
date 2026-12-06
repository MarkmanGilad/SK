#pragma warning disable OPENAI001
using OpenAI;
using Microsoft.Extensions.AI;

internal static class GptMedia
{
    public static async Task Image(string prompt)
    {
        await new OpenAI_Img().GenerateImageAsync(prompt);
    }

    public static async Task Voice(string text)
    {
        // Prepare the script with Gpt; Google TTS reads it aloud.
        using var chat = new OpenAIClient(ModelSettings.OpenAIKey).GetResponsesClient().AsIChatClient(ModelSettings.Gpt);
        var options = new ChatOptions { Instructions = "Prepare this text to read aloud. Preserve its language and meaning. Return only the narration." };
        var narration = (await chat.GetResponseAsync(text, options)).Text;
        await new Google_Voice().GenerateVoiceAsync(narration, $"voice-{Guid.NewGuid():N}.wav");
    }
}
