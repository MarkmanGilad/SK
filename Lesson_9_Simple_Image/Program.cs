public static class ImageLesson
{
    public static async Task Main(string[] args)
    {
        var prompt = string.Join(" ", args);
        if (prompt.Length == 0) prompt = "A watercolor of a fox reading in a library.";

        await GptImage.Save(prompt);
        // await GeminiImage.Save(prompt);
        // await ClaudeImage.Save(prompt);
    }
}
