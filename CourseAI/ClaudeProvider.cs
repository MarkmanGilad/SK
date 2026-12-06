using Anthropic;
using Microsoft.Extensions.AI;

namespace CourseAI;

public sealed class ClaudeProvider : CourseProvider
{
    public override string Name => "Claude";
    public override IChatClient CreateChat() => new AnthropicClient { ApiKey = CourseModels.ClaudeKey }.AsIChatClient(CourseModels.Claude);
    public override async Task<(byte[] Bytes, string Extension)> Draw(string prompt, string size, string quality) => (await ClaudeFiles.DrawPng(prompt), ".png");
}
