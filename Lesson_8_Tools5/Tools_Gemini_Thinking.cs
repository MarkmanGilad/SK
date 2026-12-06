using Google.GenAI.Types;
using System.Text.Json;

public class Tools_Gemini_Thinking
{
    public async Task Run(bool thinking = true)
    {
        var systemPrompt = """
            
                You may call tools when needed.
                Use GetDate to get today's date.
                Use GetTime to get the current time.
                Use TavilySearch when you need to search the web.
                Use GetSchema to understand the SQL database structure.
                Use RetrieveTable to run SELECT queries on the SQL database.
                Use ExecuteNonQuery only when the user explicitly asks to change data in the SQL database.
                You may use the Gemini Code Execution tool when needed.
                Use it for calculations, data analysis, plots and code-based reasoning.
            
            """;

        var tools = new DateTimeTools();
        var tavily = new TavilySearch();
        var sqlTools = new SQLTools();

        var toolsList = CreateTools();

        var gemini = new Gemini_Tools(
            model: CourseAI.CourseModels.Gemini,
            systemPrompt: systemPrompt,
            tools: toolsList);

        while (true)
        {
            Console.Write("Ask your question: ");
            var message = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(message)) return;

            const int maxRounds = 5;
            var response = await gemini.Call(message);
            SaveFiles(response.Candidates[0].Content);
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
                    outputs.Parts.Add(new Part { FunctionResponse = new FunctionResponse {
                        Id = call.Id, Name = call.Name, Response = new() { ["result"] = result }
                    }});
                }
                if (outputs.Parts.Count == 0) break;
                if (thinking)
                {
                    PrintContent(response.Candidates[0].Content);
                    PrintContent(outputs);
                }
                response = await gemini.Call([outputs], allowMoreTools: round < maxRounds);
                SaveFiles(response.Candidates[0].Content);
            }
            PrintContent(response.Candidates[0].Content);
        }
    }

    private static void PrintContent(Content content)
    {
        if (content.Parts is null) return;

        foreach (var part in content.Parts)
        {
            if (!string.IsNullOrWhiteSpace(part.Text))
            {
                Console.WriteLine(part.Text);
            }
            else if (part.FunctionCall is not null)
            {
                var call = part.FunctionCall;
                Console.WriteLine($"--- Tool call: {call.Name} ---");
                Console.WriteLine($"Arguments: {JsonSerializer.Serialize(call.Args)}");
            }
            else if (part.FunctionResponse is not null)
            {
                var resp = part.FunctionResponse;
                var result = resp.Response != null && resp.Response.TryGetValue("result", out var r)
                    ? r?.ToString()
                    : string.Empty;
                Console.WriteLine($"--- Tool result: {resp.Name} ---");
                Console.WriteLine(result);
                Console.WriteLine();
            }
            else if (part.ExecutableCode is not null)
            {
                Console.WriteLine($"--- Executable code ({part.ExecutableCode.Language}) ---");
                Console.WriteLine(part.ExecutableCode.Code);
            }
            else if (part.CodeExecutionResult is not null)
            {
                Console.WriteLine($"--- Code execution output ({part.CodeExecutionResult.Outcome}) ---");
                Console.WriteLine(part.CodeExecutionResult.Output);
                Console.WriteLine();
            }
            else if (part.InlineData is not null
                && part.InlineData.MimeType is string mime
                && mime.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
                && part.InlineData.Data is byte[] bytes
                && bytes.Length > 0)
            {
                Console.WriteLine($"--- Code execution image ({mime}) ---");
                Console.WriteLine();
            }
        }
    }

    private static void SaveFiles(Content content)
    {
        if (content.Parts is null) return;

        foreach (var part in content.Parts)
        {
            if (part.InlineData is not null
                && part.InlineData.MimeType is string mime
                && mime.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
                && part.InlineData.Data is byte[] bytes
                && bytes.Length > 0)
            {
                SaveImage(bytes, mime);
            }
        }
    }

    private static List<Tool> CreateTools()
    {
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
            Description = "Run INSERT, UPDATE, or DELETE on the SQL database " +
            "and return the number of affected rows",
            Parameters = sqlSchema
        };

        var timeDateTool = new Tool
        {
            FunctionDeclarations = [getDate, getTime]
        };

        var searchTool = new Tool
        {
            FunctionDeclarations = [tavilySearch]
        };

        var sqlTool = new Tool
        {
            FunctionDeclarations = [getSchema, retrieveTable, executeNonQuery]
        };

        var codeExecutionTool = new Tool
        {
            CodeExecution = new ToolCodeExecution()
        };

        return new List<Tool> { timeDateTool, searchTool, sqlTool, codeExecutionTool };
    }

    private static void SaveImage(byte[] bytes, string mime)
    {
        var ext = mime.Split('/').Last();
        var fileName = $"plot_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
        var folder = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Plots"));
        Directory.CreateDirectory(folder);
        var fullPath = Path.Combine(folder, fileName);
        System.IO.File.WriteAllBytes(fullPath, bytes);
        Console.WriteLine($"[Image saved: {fullPath}]");
    }
}
