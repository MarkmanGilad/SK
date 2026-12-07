using Google.GenAI;
using Google.GenAI.Types;

public static class GeminiMedia
{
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
