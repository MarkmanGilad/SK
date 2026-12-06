// נוצר על ידי Codex AI
// Run from the repository root with the .NET 10 SDK:
// dotnet run --file Lesson_8_Python_Plot/SavePythonPlot.cs
#:property PublishAot=false
#:package OpenAI@2.9.1
#:package DotNetEnv@3.1.1
#pragma warning disable OPENAI001

using DotNetEnv;
using OpenAI;
using OpenAI.Responses;

Env.NoClobber().TraversePath().Load();
var apiKey = Environment.GetEnvironmentVariable("OpenAIKey");
if (string.IsNullOrWhiteSpace(apiKey))
    apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.Error.WriteLine("Set OpenAIKey in .env or set the OPENAI_API_KEY environment variable.");
    return 1;
}

var client = new OpenAIClient(apiKey);
var options = new CreateResponseOptions { Model = "gpt-5.4" };
var sandbox = CodeInterpreterToolContainerConfiguration.CreateAutomaticContainerConfiguration([]);
options.Tools.Add(ResponseTool.CreateCodeInterpreterTool(new CodeInterpreterToolContainer(sandbox)));
options.InputItems.Add(ResponseItem.CreateUserMessageItem("""
    Use Python and matplotlib to draw a bar chart of books read by a class:
    January 12, February 18, March 15, April 24. Label the axes.
    Save the chart as /mnt/data/books.png and link to that file in your final answer.
    """));

ResponseResult response = await client.GetResponsesClient().CreateResponseAsync(options);
Console.WriteLine(response.GetOutputText());

// The assistant's message contains a reference to the PNG saved by Python.
var plot = response.OutputItems.OfType<MessageResponseItem>()
    .SelectMany(message => message.Content)
    .SelectMany(part => part.OutputTextAnnotations)
    .OfType<ContainerFileCitationMessageAnnotation>()
    .FirstOrDefault(file => string.Equals(Path.GetFileName(file.Filename), "books.png",
        StringComparison.OrdinalIgnoreCase));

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
