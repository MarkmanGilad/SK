using CourseAI;
using Google.GenAI;
using Google.GenAI.Types;

internal static class GeminiPlot
{
    public static async Task Save(string prompt)
    {
        var client = new Client(apiKey: CourseModels.GeminiKey);
        var options = new GenerateContentConfig { Tools = [new Tool { CodeExecution = new ToolCodeExecution() }] };
        var response = await client.Models.GenerateContentAsync(CourseModels.Gemini,
            prompt + " Run Python and display the plot as a PNG using matplotlib.pyplot.show().", options);
        var image = GeminiMedia.ReadImage(response);
        var folder = Directory.CreateDirectory("Plots");
        var path = Path.Combine(folder.FullName, $"plot-{Guid.NewGuid():N}{image.Extension}");
        await System.IO.File.WriteAllBytesAsync(path, image.Bytes);
        Console.WriteLine(path);
    }
}
