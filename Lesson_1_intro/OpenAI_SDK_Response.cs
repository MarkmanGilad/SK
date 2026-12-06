#pragma warning disable OPENAI001
using OpenAI.Responses;
using CourseAI;

internal static class OpenAI_SDK_Response
{
    public static async Task<string> Call(string question)
    {
        var client = new ResponsesClient(CourseModels.OpenAIKey);
        var answer = await client.CreateResponseAsync(CourseModels.Gpt, question);
        return answer.Value.GetOutputText();
    }
}
