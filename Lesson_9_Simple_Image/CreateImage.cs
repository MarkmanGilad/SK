#:property PublishAot=false
#:project ../CourseAI/CourseAI.csproj

using CourseAI;

var prompt = string.Join(" ", args.Where(arg => arg != "--claude"));
if (prompt.Length == 0) prompt = "A watercolor of a fox reading in a library.";
var png = CourseModels.UseClaude ? await ClaudeFiles.DrawPng(prompt) : await ResponsesMedia.GenerateImage(prompt);
var folder = Directory.CreateDirectory("Images");
var path = Path.Combine(folder.FullName, $"image-{Guid.NewGuid():N}.png");
await File.WriteAllBytesAsync(path, png);
Console.WriteLine(path);
