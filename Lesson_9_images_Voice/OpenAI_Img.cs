using CourseAI;

public class OpenAI_Img
{
    public async Task<byte[]> GenerateImageAsync(string prompt, string fileName = "generated.png")
    {
        var bytes = await ResponsesMedia.GenerateImage(prompt);
        var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Img"));
        var path = Path.Combine(folder.FullName, fileName);
        await File.WriteAllBytesAsync(path, bytes);
        Console.WriteLine(path);
        return bytes;
    }
}
