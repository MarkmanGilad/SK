using Anthropic;
using Microsoft.Extensions.AI;

internal static class ClaudeExample
{
    public static async Task Run(string systemPrompt)
    {
        // Create the client once and reuse it for each question.
        var client = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };
        var chat = client.AsIChatClient(ModelSettings.Claude);
        var history = new List<ChatMessage>();
        // Give the model an instruction for the whole conversation.
        var options = new ChatOptions { Instructions = systemPrompt };
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;

            // Save the new question before sending the conversation.
            history.Add(new ChatMessage(ChatRole.User, question));
            var answer = await chat.GetResponseAsync(history, options);
            Console.WriteLine(answer.Text);
            // Keep the reply so it is available with the next question.
            history.Add(new ChatMessage(ChatRole.Assistant, answer.Text));
        }
    }
}
