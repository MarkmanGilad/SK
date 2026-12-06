using CourseAI;

internal static class GeminiExample
{
    public static async Task Run(string systemPrompt)
    {
        var chat = new Gemini_SDK(CourseModels.Gemini, systemPrompt);
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;
            await foreach (var text in chat.CallStream(question)) Console.Write(text);
            Console.WriteLine();
        }
    }
}
