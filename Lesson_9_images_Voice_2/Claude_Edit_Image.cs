internal static class Claude_Edit_Image
{
    public static async Task Run()
    {
        var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Img"));
        // Editing starts with the source image as well as the prompt.
        Console.Write("Source image in Img: ");
        var source = Path.Combine(folder.FullName, Path.GetFileName(Console.ReadLine() ?? ""));
        Console.Write("Edit image prompt: ");
        var prompt = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(prompt)) return;
        var path = Path.Combine(folder.FullName, $"claude-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, await ClaudeFiles.DrawPng(prompt, source));
        Console.WriteLine(path);
    }
}
