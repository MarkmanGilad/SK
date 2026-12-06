using Anthropic;
using Microsoft.Extensions.AI;

internal static class ClaudeExample
{
    public static async Task Run()
    {
        // Create the client once and reuse it for each question.
        var client = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };
        var chat = client.AsIChatClient(ModelSettings.Claude);
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;

            // Send the question to the model.
            var answer = await chat.GetResponseAsync(question);
            Console.WriteLine(answer.Text);
        }
    }
}
