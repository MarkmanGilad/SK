#pragma warning disable OPENAI001
using OpenAI.Responses;

internal static class OpenAI_SDK_Response
{
    public static async Task<string> Call(string question)
    {
        // Create the SDK client with this provider's API key.
        var client = new ResponsesClient(ModelSettings.OpenAIKey);

        // Send one question to the model.
        var answer = await client.CreateResponseAsync(ModelSettings.Gpt, question);
        return answer.Value.GetOutputText();
    }
}
