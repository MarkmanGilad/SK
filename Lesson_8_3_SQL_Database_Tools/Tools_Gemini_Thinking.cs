using Google.GenAI.Types;
using System.Text.Json;

public class Tools_Gemini_Thinking
{
    public async Task Run()
    {
        var systemPrompt = """
                You may call tools when needed.
                Use GetDate to get today's date.
                Use GetTime to get the current time.
                Use TavilySearch when you need to search the web.
                Use GetSchema to understand the SQL database structure.
                Use RetrieveTable to run SELECT queries on the SQL database.
                Use ExecuteNonQuery only when the user explicitly asks to change data in the SQL database.
                """;

        var tools = new DateTimeTools();
        var tavily = new TavilySearch();
        // Add the course database to the clock and web search tools.
        var sqlTools = new SQLTools();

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

        var sqlSchema = new Schema
        {
            Type = Google.GenAI.Types.Type.Object,
            Properties = new Dictionary<string, Schema>
            {
                ["sql"] = new Schema { Type = Google.GenAI.Types.Type.String }
            },
            Required = new List<string> { "sql" }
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

        var getSchema = new FunctionDeclaration
        {
            Name = "GetSchema",
            Description = "Get the structure of the SQL database",
            Parameters = noParamsSchema
        };

        var retrieveTable = new FunctionDeclaration
        {
            Name = "RetrieveTable",
            Description = "Run a SELECT query on the SQL database and return the result as JSON",
            Parameters = sqlSchema
        };

        var executeNonQuery = new FunctionDeclaration
        {
            Name = "ExecuteNonQuery",
            Description = "Run INSERT, UPDATE, or DELETE on the SQL database and return the number of affected rows",
            Parameters = sqlSchema
        };

        var tool = new Tool
        {
            FunctionDeclarations = [ getDate, getTime, tavilySearch, getSchema, retrieveTable, executeNonQuery ]
        };

        var gemini = new Gemini_Tools(
            model: ModelSettings.Gemini,
            systemPrompt: systemPrompt,
            tools: new List<Tool> { tool });

        while (true)
        {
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
                        else if (call.Name == "GetSchema")
                            result = sqlTools.GetSchema();
                        else if (call.Name == "RetrieveTable")
                            result = sqlTools.RetrieveTable(call.Args["sql"].ToString()!);
                        else if (call.Name == "ExecuteNonQuery")
                            result = sqlTools.ExecuteNonQuery(call.Args["sql"].ToString()!).ToString();
                        else
                            result = "Unknown tool: " + call.Name;
                    }
                    catch (Exception error)
                    {
                        result = "Tool error: " + error.Message;
                    }
                    Console.WriteLine($"Tool: {call.Name} -> {result}");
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
}
