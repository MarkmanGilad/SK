using OpenAI;
using OpenAI.Responses;
using Microsoft.Extensions.AI;

namespace CourseAI;

public sealed class GptProvider : CourseProvider
{
    public override string Name => "GPT";
    public override IChatClient CreateChat() => new OpenAIClient(CourseModels.OpenAIKey).GetResponsesClient().AsIChatClient(CourseModels.Gpt);
    public override async Task<(byte[] Bytes, string Extension)> Draw(string prompt, string size, string quality) {
        var dimensions = ImageGenerationToolSize.W1024xH1024;
        if (size == "1536x1024") dimensions = ImageGenerationToolSize.W1536xH1024;
        if (size == "1024x1536") dimensions = ImageGenerationToolSize.W1024xH1536;
        var tool = ResponseTool.CreateImageGenerationTool(CourseModels.Image, quality: quality == "hd" ? "high" : "medium",
            size: dimensions);
        return (await ResponsesMedia.GenerateImage(prompt, tool), ".png");
    }
}
