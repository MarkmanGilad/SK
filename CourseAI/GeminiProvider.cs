using Google.GenAI;
using Microsoft.Extensions.AI;

namespace CourseAI;

public sealed class GeminiProvider : CourseProvider
{
    public override Task<string> PrepareNarration(string text) => Task.FromResult(text);
    public override string Name => "Gemini";
    public override IChatClient CreateChat() => new Client(apiKey: CourseModels.GeminiKey).AsIChatClient(CourseModels.Gemini);
    public override Task<(byte[] Bytes, string Extension)> Draw(string prompt, string size, string quality) => GeminiMedia.GenerateImage(prompt);
}
