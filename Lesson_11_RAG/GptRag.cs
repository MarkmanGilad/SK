using CourseAI;
using Microsoft.Extensions.AI;

internal static class GptRag
{
    public static async Task Run()
    {
        var chat = new RagChat();
        while (true)
        {
            Console.Write("You: ");
            var question = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(question) || question.ToLower() == "quit")
                break;

            var answer = await chat.GetAnswer(question);
            Console.WriteLine($"AI: {answer}\n");
        }

        Console.WriteLine("Goodbye!");
    }
}
