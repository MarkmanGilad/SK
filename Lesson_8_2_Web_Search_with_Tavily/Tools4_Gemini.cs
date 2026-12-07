using Google.GenAI.Types;

public class Tools4_Gemini
{
    public async Task Run()
    {
        var systemPrompt = """
                You may call tools when needed.
                Use GetDate to get today's date.
                Use GetTime to get the current time.
                Use TavilySearch when you need to search the web.
                """;

        var tools = new DateTimeTools();
        // Keep the clock tools and add a web search tool.
        var tavily = new TavilySearch();

        var noParamsSchema = new Schema { Type = Google.GenAI.Types.Type.Object };
        var tavilySchema = new Schema
        {
            Type = Google.GenAI.Types.Type.Object,
            Properties = new Dictionary<string, Schema>
            {
                ["query"] = new Schema { Type = Google.GenAI.Types.Type.String }
            },
            Required = new List<string> { "query" }
        };
        
        var getDate = new FunctionDeclaration
        {
            Name = "GetDate",
            Description = "Get today's date",
            Parameters = noParamsSchema
        };

        var getTime = new FunctionDeclaration
        {
            Name = "GetTime",
            Description = "Get the current time",
            Parameters = noParamsSchema
        };

        var tavilySearch = new FunctionDeclaration
        {
            Name = "TavilySearch",
            Description = "Search the web and return results for a query",
            Parameters = tavilySchema
        };

        var tool = new Tool
        {
            FunctionDeclarations = [ getDate, getTime, tavilySearch ]
        };

        var gemini = new Gemini_Tools(
            model: ModelSettings.Gemini,
            systemPrompt: systemPrompt,
            tools: new List<Tool> { tool });

        Console.Write("Ask your question: ");
        var message = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(message)) return;

        const int maxRounds = 5;
        var response = await gemini.Call(message);
        for (int round = 1; round <= maxRounds; round++)
        {
            var outputs = new Content { Role = "user", Parts = [] };
            foreach (var part in response.Candidates[0].Content.Parts)
            {
                var call = part.FunctionCall;
                if (call is null) continue;
                string result;
                try
                {
                    if (call.Name == "GetDate")
                        result = tools.GetDate();
                    else if (call.Name == "GetTime")
                        result = tools.GetTime();
                    else if (call.Name == "TavilySearch")
                        result = await tavily.Search(call.Args["query"].ToString()!);
                    else
                        result = "Unknown tool: " + call.Name;
                }
                catch (Exception error)
                {
                    result = "Tool error: " + error.Message;
                }
                outputs.Parts.Add(new Part { FunctionResponse = new FunctionResponse {
                    Id = call.Id, Name = call.Name, Response = new() { ["result"] = result }
                }});
            }
            if (outputs.Parts.Count == 0) break;
            response = await gemini.Call([outputs], allowMoreTools: round < maxRounds);
        }
        Console.WriteLine(Gemini_Tools.AnswerText(response));
    }
}
