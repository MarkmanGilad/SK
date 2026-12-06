using Google.GenAI;
using Google.GenAI.Types;

namespace CourseAI;

public static class GeminiMedia
{
    public static async Task<(byte[] Bytes, string Extension)> GenerateImage(string prompt)
    {
        var client = new Client(apiKey: CourseModels.GeminiKey);
        var config = new GenerateContentConfig {
            ResponseModalities = ["TEXT", "IMAGE"]
        };
        var answer = await client.Models.GenerateContentAsync("gemini-3.1-flash-image", prompt, config);
        return ReadImage(answer);
    }

    public static (byte[] Bytes, string Extension) ReadImage(GenerateContentResponse answer)
    {
        foreach (var candidate in answer.Candidates ?? [])
        {
            foreach (var part in candidate.Content?.Parts ?? [])
            {
                var image = part.InlineData;
                if (image?.Data == null) continue;
                if (image.MimeType == "image/png") return (image.Data, ".png");
                if (image.MimeType == "image/jpeg") return (image.Data, ".jpg");
                if (image.MimeType == "image/webp") return (image.Data, ".webp");
            }
        }
        throw new InvalidOperationException("Gemini returned no supported image.");
    }
}
