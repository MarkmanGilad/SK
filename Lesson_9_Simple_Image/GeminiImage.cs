using CourseAI;

internal static class GeminiImage
{
    public static async Task Save(string prompt)
    {
        var image = await GeminiMedia.GenerateImage(prompt);
        var folder = Directory.CreateDirectory("Images");
        var path = Path.Combine(folder.FullName, $"image-{Guid.NewGuid():N}{image.Extension}");
        await File.WriteAllBytesAsync(path, image.Bytes);
        Console.WriteLine(path);
    }
}
