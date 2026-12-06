#pragma warning disable OPENAI001
using OpenAI;
using Microsoft.Extensions.AI;

internal static class GptProvider
{
    public static IChatClient CreateChat() => new OpenAIClient(ModelSettings.OpenAIKey).GetResponsesClient().AsIChatClient(ModelSettings.Gpt);
}
