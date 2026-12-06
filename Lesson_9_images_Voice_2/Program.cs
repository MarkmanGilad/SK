using CourseAI;

bool create = args.Contains("--create");
if (CourseModels.UseClaude)
{
    var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Img"));
    string? source = null;
    if (!create)
    {
        Console.Write("Source image in Img: ");
        source = Path.Combine(folder.FullName, Path.GetFileName(Console.ReadLine() ?? ""));
    }
    Console.Write(create ? "Image description: " : "Edit instructions: ");
    var prompt = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(prompt)) return;
    var output = Path.Combine(folder.FullName, $"claude-{Guid.NewGuid():N}.png");
    await File.WriteAllBytesAsync(output, await ClaudeFiles.DrawPng(prompt, source));
    Console.WriteLine(output);
}
else if (CourseModels.Provider == "gpt")
{
    if (create) await new GPT_Create_Image().Run();
    else await new GPT_Edit_Image().Run();
}
else if (create) await new Gemini_Create_Image().Run();
else await new Gemini_Edit_Image().Run();
