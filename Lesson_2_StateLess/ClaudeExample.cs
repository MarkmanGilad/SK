using Anthropic;
using Microsoft.Extensions.AI;
using CourseAI;

internal static class ClaudeExample
{
    public static async Task Run()
    {
        var client = new AnthropicClient { ApiKey = CourseModels.ClaudeKey };
        var chat = client.AsIChatClient(CourseModels.Claude);
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;

            var answer = await chat.GetResponseAsync(question);
            Console.WriteLine(answer.Text);
        }
    }
}
