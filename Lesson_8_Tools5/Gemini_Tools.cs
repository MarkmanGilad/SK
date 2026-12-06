using Google.GenAI;
using Google.GenAI.Types;
using System.Text.Json;

public class Gemini_Tools
{
    private readonly Client GeminiModel;
    private readonly string Model;
    private readonly List<Content> history = new();
    private readonly string? systemPrompt;
    private readonly List<Tool>? tools;

    public List<Content> GetHistory()
    {
        return history;
    }

    public Gemini_Tools(string model, string? systemPrompt = null, List<Tool>? tools = null)
    {
        GeminiModel = new Client(apiKey: CourseAI.CourseModels.GeminiKey);
        Model = model;
        this.systemPrompt = systemPrompt;
        this.tools = tools;
    }

    public Task<GenerateContentResponse> Call(string userMessage)
    {
        var newItems = new List<Content>
        {
            new Content { Role = "user", Parts = [ new Part { Text = userMessage } ] }
        };

        return Call(newItems);
    }

    public async Task<GenerateContentResponse> Call(List<Content> newItems, bool allowMoreTools = true)
    {
        foreach (var item in newItems)
        {
            history.Add(item);
        }

        var config = CreateConfig(allowMoreTools);

        var response = await GeminiModel.Models.GenerateContentAsync(model: Model, contents: history, config: config);
        var candidate = response.Candidates?.FirstOrDefault();
        if (candidate?.Content?.Parts == null)
            throw new InvalidOperationException("Gemini returned no answer. " + response.PromptFeedback?.BlockReason);
        history.Add(candidate.Content);
        return response;
    }

    private GenerateContentConfig CreateConfig(bool allowMoreTools)
    {
        var config = new GenerateContentConfig();

        if (!string.IsNullOrWhiteSpace(systemPrompt))
        {
            config.SystemInstruction = new Content { Parts = [ new Part { Text = systemPrompt } ] };
        }

        if (allowMoreTools && tools is not null)
        {
            config.Tools = tools;
            config.ToolConfig = new ToolConfig
            {
                IncludeServerSideToolInvocations = true
            };
        }

        return config;
    }
}
