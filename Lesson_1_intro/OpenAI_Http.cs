using System.Net.Http.Json;
using System.Text;

internal static class OpenAI_Http
{
    public static async Task<string> Call(string question)
    {
        // The API key identifies the account making the request.
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {ModelSettings.OpenAIKey}");
        var url = "https://api.openai.com/v1/responses";
        var request = new { model = ModelSettings.Gpt, input = question };

        // Send the question as JSON, then read the text from the response.
        using var response = await client.PostAsJsonAsync(url, request);
        response.EnsureSuccessStatusCode();
        var answer = await response.Content.ReadFromJsonAsync<Answer>();

        var text = new StringBuilder();
        foreach (var item in answer!.Output)
            if (item.Type == "message")
                foreach (var part in item.Content!)
                    if (part.Type == "output_text") text.Append(part.Text);
        return text.ToString();
    }

    private record Answer(Item[] Output);
    private record Item(string Type, Part[]? Content);
    private record Part(string Type, string? Text);
}
