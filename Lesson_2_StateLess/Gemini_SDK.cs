using Google.GenAI;

public class Gemini_SDK
{
    private readonly Client client;
    private readonly string model;

    public Gemini_SDK(string model)
    {
        // Create the client once and reuse it for each question.
        client = new Client(apiKey: ModelSettings.GeminiKey);
        this.model = model;
    }

    public async Task<string> Call(string question)
    {
        // Send the question to the model.
        var answer = await client.Models.GenerateContentAsync(model, question);
        var text = answer.Text ?? "";
        return text;
    }
}
