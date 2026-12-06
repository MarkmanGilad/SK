using CourseAI;

internal static class ClaudePdf
{
    public static async Task Run(string path)
    {
        byte[] pdf = await File.ReadAllBytesAsync(path);
        var claude = new CourseAI.ClaudeChat("Answer only from the supplied PDF. Cite the page or say when the answer is missing.");
        var document = new Microsoft.Extensions.AI.DataContent(pdf, "application/pdf");
        bool first = true;
        while (true)
        {
            Console.Write("Question (blank or quit to exit): ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question) || question.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;
            var message = new Microsoft.Extensions.AI.ChatMessage(Microsoft.Extensions.AI.ChatRole.User, question);
            if (first) message.Contents.Insert(0, document);
            Console.WriteLine(await claude.Call(message));
            first = false;
        }
    }
}
