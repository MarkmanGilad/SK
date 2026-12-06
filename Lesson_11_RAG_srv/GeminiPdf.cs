using CourseAI;
using Google.GenAI;
using Google.GenAI.Types;

internal static class GeminiPdf
{
    public static async Task Run(string path)
    {
        var pdf = await System.IO.File.ReadAllBytesAsync(path);
        var client = new Client(apiKey: CourseModels.GeminiKey);
        var history = new List<Content>();
        var document = Part.FromBytes(pdf, "application/pdf");
        var options = new GenerateContentConfig { SystemInstruction = new Content { Parts = [new Part {
            Text = "Answer only from this PDF. Cite the page or say when the answer is missing."
        }] } };
        while (true)
        {
            Console.Write("Question (blank or quit to exit): ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question) || question.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;
            var message = new Content { Role = "user", Parts = [] };
            if (history.Count == 0) message.Parts.Add(document);
            message.Parts.Add(new Part { Text = question });
            history.Add(message);
            var answer = await client.Models.GenerateContentAsync(CourseModels.Gemini, history, options);
            history.Add(answer.Candidates[0].Content);
            Console.WriteLine(answer.Text);
        }
    }
}
