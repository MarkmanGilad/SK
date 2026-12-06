#pragma warning disable OPENAI001
using OpenAI;
using OpenAI.Responses;

public static class ResponsesMedia
{
    public static async Task<byte[]> GenerateImage(string prompt, ResponseTool? tool = null)
    {
        var options = new CreateResponseOptions { Model = ModelSettings.Gpt };
        options.Tools.Add(tool ?? ResponseTool.CreateImageGenerationTool(model: ModelSettings.Image));
        options.InputItems.Add(ResponseItem.CreateUserMessageItem("Generate an image. " + prompt));
        ResponseResult response = await new OpenAIClient(ModelSettings.OpenAIKey).GetResponsesClient().CreateResponseAsync(options);
        foreach (var item in response.OutputItems)
        {
            if (item is ImageGenerationCallResponseItem image && image.ImageResultBytes != null)
                return image.ImageResultBytes.ToArray();
        }
        throw new InvalidOperationException("The response contained no generated image. " + response.GetOutputText());
    }
}
