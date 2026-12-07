#pragma warning disable OPENAI001
using OpenAI;
using OpenAI.Responses;

public static class ResponsesMedia
{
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
