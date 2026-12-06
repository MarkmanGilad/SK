using CourseAI;

internal static class GptImage
{
    public static async Task Save(string prompt)
    {
        var png = await ResponsesMedia.GenerateImage(prompt);
        var folder = Directory.CreateDirectory("Images");
        var path = Path.Combine(folder.FullName, $"image-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, png);
        Console.WriteLine(path);
    }
}
