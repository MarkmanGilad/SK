using DotNetEnv;
using Google.GenAI;



public class Gemini_SDK
{
    public static async Task<string> Call()
    {
        Env.NoClobber().TraversePath().Load();
        var geminiKey = CourseAI.CourseModels.GeminiKey;
        
        string model = CourseAI.CourseModels.Gemini;

        // User prompt message
        Console.Write("You (Gemini_SDK) >> ");
        var userMessage = Console.ReadLine();

        // Create Gemini model
        var geminiModel = new Client(apiKey: geminiKey);

        // Send the request
        var response = await geminiModel.Models.GenerateContentAsync(model: CourseAI.CourseModels.Gemini, contents: userMessage);

        // Get the response content
        var text = response.Candidates[0].Content.Parts[0].Text;
        return text;
    }
}
