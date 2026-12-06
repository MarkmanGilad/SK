using Google.GenAI;
using Google.GenAI.Types;
using DotNetEnv;

public class GoogleImg
{
    private readonly Client _imageClient;
    private readonly string _imgFolder;
    private string Model;

    public GoogleImg(string model = "gemini-3.1-flash-image")
    {
        Env.NoClobber().TraversePath().Load();
        var apiKey = CourseAI.CourseModels.GeminiKey;
        _imageClient = new Client(apiKey: apiKey);
        _imgFolder = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Img");
        Model = model;
    }
    
    public async Task<byte[]> GenerateImageAsync(string prompt, string fileName = "generated.png")
    {
        var response = await _imageClient.Models.GenerateContentAsync(Model, prompt,
            new GenerateContentConfig { ResponseModalities = ["IMAGE", "TEXT"] });
        var image = response.Candidates?.SelectMany(c => c.Content?.Parts ?? [])
            .Select(part => part.InlineData).FirstOrDefault(data => data?.MimeType?.StartsWith("image/") == true);
        byte[] imageBytes = image?.Data ?? throw new InvalidOperationException("Gemini returned no image.");
        Directory.CreateDirectory(_imgFolder);
        fileName = Path.ChangeExtension(fileName, image.MimeType == "image/jpeg" ? ".jpg" : ".png");
        string savePath = Path.Combine(_imgFolder, fileName);
        await System.IO.File.WriteAllBytesAsync(savePath, imageBytes);
        Console.WriteLine($"Generated: {Path.GetFullPath(savePath)}");
        return imageBytes;
    }
}
