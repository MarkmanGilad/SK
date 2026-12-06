using CourseAI;

internal static class Claude_Create_Image
{
    public static async Task Run()
    {
        var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Img"));
        Console.Write("Create image prompt: ");
        var prompt = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(prompt)) return;
        var path = Path.Combine(folder.FullName, $"claude-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, await ClaudeFiles.DrawPng(prompt));
        Console.WriteLine(path);
    }
}
