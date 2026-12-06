#pragma warning disable OPENAI001
using OpenAI.Responses;

internal static class GptImage
{
    public static async Task Save(string prompt)
    {
        // Ask GPT to use the hosted image tool.
        var client = new ResponsesClient(ModelSettings.OpenAIKey);
        var request = new CreateResponseOptions { Model = ModelSettings.Gpt };
        request.Tools.Add(ResponseTool.CreateImageGenerationTool(model: ModelSettings.Image));
        request.InputItems.Add(ResponseItem.CreateUserMessageItem("Generate an image. " + prompt));
        ResponseResult answer = await client.CreateResponseAsync(request);

        // The SDK gives us the image bytes, ready to write to a file.
        var image = answer.OutputItems.OfType<ImageGenerationCallResponseItem>()
            .FirstOrDefault(item => item.ImageResultBytes != null);
        if (image?.ImageResultBytes == null)
            throw new InvalidOperationException("GPT returned no image. " + answer.GetOutputText());

        var folder = Directory.CreateDirectory("Images");
        var path = Path.Combine(folder.FullName, $"image-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, image.ImageResultBytes.ToArray());
        Console.WriteLine(path);
    }
}
