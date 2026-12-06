using System.Text;
using System.Text.Json;
using DotNetEnv;


namespace Lesson_1_intro
{
    public class OpenAI_Http
    {
        public static async Task<string> Call()
        {
            Env.NoClobber().TraversePath().Load();
            var OpenAIKey = CourseAI.CourseModels.OpenAIKey;
            string model = CourseAI.CourseModels.Gpt;

            // User prompt message
            Console.Write("You (OpenAI_Http) >> ");
            var userMessage = Console.ReadLine();

            // Create HTTP client
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {OpenAIKey}");

            // Build the API URL
            var url = "https://api.openai.com/v1/responses";

            // Create the request payload
            var payload = new { model, input = userMessage };

            // Send the HTTP request
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            // Parse the response
            var json = await response.Content.ReadAsStringAsync();
            using var result = JsonDocument.Parse(json);
            var text = result.RootElement.GetProperty("output").EnumerateArray()
                .Where(item => item.GetProperty("type").GetString() == "message")
                .SelectMany(item => item.GetProperty("content").EnumerateArray())
                .Where(part => part.GetProperty("type").GetString() == "output_text")
                .Select(part => part.GetProperty("text").GetString());
            return string.Concat(text);
        }
    }
}
