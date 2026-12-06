#pragma warning disable OPENAI001
using OpenAI;
using OpenAI.Responses;
using CourseAI;

internal static class GptPlot
{
    public static async Task Save(string prompt)
    {
        var client = new OpenAIClient(CourseModels.OpenAIKey);
        var options = new CreateResponseOptions { Model = CourseModels.Gpt };
        var sandbox = CodeInterpreterToolContainerConfiguration.CreateAutomaticContainerConfiguration([]);
        options.Tools.Add(ResponseTool.CreateCodeInterpreterTool(new CodeInterpreterToolContainer(sandbox)));
        options.InputItems.Add(ResponseItem.CreateUserMessageItem(prompt + " Save /mnt/data/books.png and link to it in your answer."));

        ResponseResult response = await client.GetResponsesClient().CreateResponseAsync(options);
        Console.WriteLine(response.GetOutputText());

        // The assistant's message contains a reference to the PNG saved by Python.
        ContainerFileCitationMessageAnnotation? plot = null;
        foreach (var file in ResponsesMedia.GetFiles(response))
        {
            if (Path.GetFileName(file.Filename).Equals("books.png", StringComparison.OrdinalIgnoreCase))
            {
                plot = file;
                break;
            }
        }

        if (plot is null)
        {
            throw new InvalidOperationException("Missing books.png");
        }

        var download = await client.GetContainerClient().DownloadContainerFileAsync(plot.ContainerId, plot.FileId);
        var folder = Directory.CreateDirectory("Plots");
        var path = Path.Combine(folder.FullName, $"books-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, download.Value.ToArray());
        Console.WriteLine($"Saved chart: {path}");
    }
}
