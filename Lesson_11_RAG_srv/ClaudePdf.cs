using Anthropic;
using Microsoft.Extensions.AI;

internal static class ClaudePdf
{
    public static async Task Run(string path)
    {
        byte[] pdf = await File.ReadAllBytesAsync(path);
        var client = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };
        using var chat = client.AsIChatClient(ModelSettings.Claude);
        var history = new List<ChatMessage>();
        var options = new ChatOptions { Instructions = "Answer only from the supplied PDF. Cite the page or say when the answer is missing." };
        var document = new DataContent(pdf, "application/pdf");
        while (true)
        {
            Console.Write("Question (blank or quit to exit): ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question) || question.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;
            var message = new ChatMessage(ChatRole.User, question);
            // Attach the PDF once. Later questions reuse it through the chat history.
            if (history.Count == 0) message.Contents.Insert(0, document);
            history.Add(message);
            var answer = await chat.GetResponseAsync(history, options);
            history.AddMessages(answer);
            Console.WriteLine(answer.Text);
        }
    }
}
