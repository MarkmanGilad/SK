#pragma warning disable OPENAI001
using OpenAI.Responses;

public class OpenAI_SDK_Response
{
    private readonly ResponsesClient client;
    private readonly string model;

    public OpenAI_SDK_Response(string model)
    {
        // Create the client once and reuse it for each question.
        client = new ResponsesClient(ModelSettings.OpenAIKey);
        this.model = model;
    }

    public async Task<string> Call(string question)
    {
        // Send the question to the model.
        ResponseResult answer = await client.CreateResponseAsync(model, question);
        var text = answer.GetOutputText();
        return text;
    }
}
