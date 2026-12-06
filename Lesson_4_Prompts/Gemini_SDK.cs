using Google.GenAI;
using Google.GenAI.Types;

public class Gemini_SDK
{
    private readonly Client client;
    private readonly string model;
    private readonly List<Content> history = new();
    private readonly GenerateContentConfig options = new();

    public Gemini_SDK(string model, string? systemPrompt = null)
    {
        // Create the client once and reuse it for each question.
        client = new Client(apiKey: ModelSettings.GeminiKey);
        this.model = model;

        // Give the model an instruction for the whole conversation.
        if (!string.IsNullOrEmpty(systemPrompt))
        {
            options.SystemInstruction = new Content { Parts = [new Part { Text = systemPrompt }] };
        }
    }

    public async Task<string> Call(string question)
    {
        // Save the new question before sending the conversation.
        history.Add(new Content { Role = "user", Parts = [new Part { Text = question }] });

        // Send the questions and replies in their original order.
        var answer = await client.Models.GenerateContentAsync(model, history, options);
        var text = answer.Text ?? "";

        // Keep the reply so it is available with the next question.
        history.Add(new Content { Role = "model", Parts = [new Part { Text = text }] });
        return text;
    }
}
