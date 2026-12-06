using CourseAI;

bool image = args.Contains("--image");
Console.Write(image ? "Image description >> " : "Text to read aloud >> ");
var prompt = Console.ReadLine();
if (string.IsNullOrWhiteSpace(prompt)) return;
if (image)
{
    if (CourseModels.Provider == "gemini") await new GoogleImg().GenerateImageAsync(prompt);
    else if (CourseModels.UseClaude)
    {
        var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Img"));
        var path = Path.Combine(folder.FullName, $"claude-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, await ClaudeFiles.DrawPng(prompt));
        Console.WriteLine(path);
    }
    else await new OpenAI_Img().GenerateImageAsync(prompt);
}
else
{
    if (CourseModels.UseClaude)
        prompt = await new ClaudeChat("Prepare this text for reading aloud, preserving its meaning and language. Return only the narration.").Call(prompt);
    await new Google_Voice().GenerateVoiceAsync(prompt, $"voice-{Guid.NewGuid():N}.wav");
}
