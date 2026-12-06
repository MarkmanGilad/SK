using CourseAI;

internal static class ClaudePlot
{
    public static async Task Save(string prompt)
    {
        var png = await ClaudeFiles.DrawPng(prompt);
        var folder = Directory.CreateDirectory("Plots");
        var path = Path.Combine(folder.FullName, $"plot-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, png);
        Console.WriteLine(path);
    }
}
