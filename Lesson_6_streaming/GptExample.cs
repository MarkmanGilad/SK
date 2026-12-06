using CourseAI;

internal static class GptExample
{
    public static async Task Run(string systemPrompt)
    {
        var chat = new OpenAI_SDK_Response(CourseModels.Gpt, systemPrompt);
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
