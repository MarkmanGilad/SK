using Google.GenAI;
using Microsoft.Extensions.AI;

internal static class GeminiProvider
{
    public static IChatClient CreateChat() => new Client(apiKey: ModelSettings.GeminiKey).AsIChatClient(ModelSettings.Gemini);
}
