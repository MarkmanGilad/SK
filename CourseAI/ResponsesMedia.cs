using OpenAI;
using OpenAI.Responses;

namespace CourseAI;

public static class ResponsesMedia
{
    public static async Task<byte[]> GenerateImage(string prompt, ResponseTool? tool = null)
    {
        var options = new CreateResponseOptions { Model = CourseModels.Gpt };
        options.Tools.Add(tool ?? ResponseTool.CreateImageGenerationTool(model: CourseAI.CourseModels.Image));
        options.InputItems.Add(ResponseItem.CreateUserMessageItem("Generate an image. " + prompt));
        ResponseResult response = await new OpenAIClient(CourseModels.OpenAIKey).GetResponsesClient().CreateResponseAsync(options);
        foreach (var item in response.OutputItems)
        {
            if (item is ImageGenerationCallResponseItem image && image.ImageResultBytes != null)
                return image.ImageResultBytes.ToArray();
        }
        throw new InvalidOperationException("The response contained no generated image. " + response.GetOutputText());
    }

    public static List<ContainerFileCitationMessageAnnotation> GetFiles(ResponseResult response)
    {
        var files = new List<ContainerFileCitationMessageAnnotation>();
        foreach (var item in response.OutputItems)
        {
            if (item is not MessageResponseItem message) continue;
            foreach (var part in message.Content)
            {
                foreach (var annotation in part.OutputTextAnnotations)
                {
                    if (annotation is ContainerFileCitationMessageAnnotation file) files.Add(file);
                }
            }
        }
        return files;
    }
}
