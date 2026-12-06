#pragma warning disable OPENAI001
using OpenAI.Responses;

public class OpenAI_SDK_Response
{
    private readonly ResponsesClient client;
    private readonly string model;
    private readonly List<ResponseItem> history = new();

    public OpenAI_SDK_Response(string model, string? systemPrompt = null)
    {
        // Create the client once and reuse it for each question.
        client = new ResponsesClient(ModelSettings.OpenAIKey);
        this.model = model;

        // Give the model an instruction for the whole conversation.
        if (!string.IsNullOrEmpty(systemPrompt))
        {
            history.Add(ResponseItem.CreateSystemMessageItem(systemPrompt));
        }
    }

    public async Task<string> Call(string question)
    {
        // Save the new question before sending the conversation.
        history.Add(ResponseItem.CreateUserMessageItem(question));

        // Send the questions and replies in their original order.
        ResponseResult answer = await client.CreateResponseAsync(model, history);
        var text = answer.GetOutputText();

        // Keep the reply so it is available with the next question.
        history.Add(ResponseItem.CreateAssistantMessageItem(text));
        return text;
    }
}
