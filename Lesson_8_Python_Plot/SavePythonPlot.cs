// נוצר על ידי Codex AI
// Run from the repository root with the .NET 10 SDK:
// dotnet run --file Lesson_8_Python_Plot/SavePythonPlot.cs
#:property PublishAot=false
#:project ../CourseAI/CourseAI.csproj
#pragma warning disable OPENAI001

using CourseAI;
using OpenAI;
using OpenAI.Responses;

const string prompt = "Use Python and matplotlib to draw a bar chart of books read by a class: January 12, February 18, March 15, April 24. Label the axes.";
if (CourseModels.UseClaude)
{
    var output = Directory.CreateDirectory("Plots");
    var filename = Path.Combine(output.FullName, $"books-{Guid.NewGuid():N}.png");
    await File.WriteAllBytesAsync(filename, await ClaudeFiles.DrawPng(prompt));
    Console.WriteLine(filename);
    return 0;
}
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
    Console.Error.WriteLine("The response did not include a link to books.png.");
    return 1;
}

var download = await client.GetContainerClient().DownloadContainerFileAsync(plot.ContainerId, plot.FileId);
var folder = Directory.CreateDirectory("Plots");
var path = Path.Combine(folder.FullName, $"books-{Guid.NewGuid():N}.png");
await File.WriteAllBytesAsync(path, download.Value.ToArray());
Console.WriteLine($"Saved chart: {path}");
return 0;
