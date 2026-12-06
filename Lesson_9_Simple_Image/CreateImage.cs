// נוצר על ידי Codex AI
// Run from the repository root with the .NET 10 SDK:
// dotnet run --file Lesson_9_Simple_Image/CreateImage.cs
// To supply your own prompt, append: -- "A watercolor of a lighthouse"
#:property PublishAot=false
#:package OpenAI@2.9.1
#:package DotNetEnv@3.1.1

using DotNetEnv;
using OpenAI.Images;

Env.NoClobber().TraversePath().Load();
var apiKey = Environment.GetEnvironmentVariable("OpenAIKey");
if (string.IsNullOrWhiteSpace(apiKey))
    apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.Error.WriteLine("Set OpenAIKey in .env or set the OPENAI_API_KEY environment variable.");
    return 1;
}

var prompt = args.Length > 0 ? string.Join(" ", args) : "A watercolor of a fox reading in a library.";
var client = new ImageClient("gpt-image-2.6-flare", apiKey);
GeneratedImage image = await client.GenerateImageAsync(prompt);

var folder = Directory.CreateDirectory("Images");
var path = Path.Combine(folder.FullName, $"image-{Guid.NewGuid():N}.png");
await File.WriteAllBytesAsync(path, image.ImageBytes.ToArray());
Console.WriteLine($"Saved image: {path}");
return 0;
