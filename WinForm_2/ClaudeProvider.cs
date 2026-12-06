using Anthropic;
using Microsoft.Extensions.AI;

internal static class ClaudeProvider
{
    public static IChatClient CreateChat() => new AnthropicClient { ApiKey = ModelSettings.ClaudeKey }.AsIChatClient(ModelSettings.Claude);
}
