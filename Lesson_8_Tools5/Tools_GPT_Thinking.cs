
#pragma warning disable OPENAI001
using OpenAI.Responses;
using System.Text.Json;

public class Tools_GPT_Thinking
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
                You may use the Code Interpreter tool when needed.
                Use it for calculations, data analysis, plots and code-based reasoning. Save generated files in /mnt/data and link to each file in your final answer.
                Always EXECUTE code using the Code Interpreter tool. Never just show code as text.
                You may use the image generation tool to edit images.
                When the user asks to edit an image, use the provided image and the prompt to create the edited version.
                After editing an image, always return a short text explaining what you changed.
                You may use the OpenAI server web search tool when needed.
                Use it especially for current events, recent news, and changing information.
                """;

        var tools = new DateTimeTools();
        var tavily = new TavilySearch();
        var sqlTools = new SQLTools();

        var toolsList = CreateTools();

        var openai = new OpenAI_Tools(
            model: CourseAI.CourseModels.Gpt,
            systemPrompt: systemPrompt,
            tools: toolsList);

        while (true)
        {
            Console.Write("Ask your question: ");
            var message = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(message)) return;

            const int maxRounds = 5;
            var response = await openai.Call(message);
            await SaveFiles(response);
            for (int round = 1; round <= maxRounds; round++)
            {
                var outputs = new List<ResponseItem>();
                foreach (var item in response.OutputItems)
                {
                    if (item is not FunctionCallResponseItem call) continue;
                    string result;
                    try
                    {
                        var args = call.FunctionArguments.ToObjectFromJson<Dictionary<string, string>>()!;
                        if (call.FunctionName == "GetDate")
                            result = tools.GetDate();
                        else if (call.FunctionName == "GetTime")
                            result = tools.GetTime();
                        else if (call.FunctionName == "TavilySearch")
                            result = await tavily.Search(args["query"]);
                        else if (call.FunctionName == "GetSchema")
                            result = sqlTools.GetSchema();
                        else if (call.FunctionName == "RetrieveTable")
                            result = sqlTools.RetrieveTable(args["sql"]);
                        else if (call.FunctionName == "ExecuteNonQuery")
                            result = sqlTools.ExecuteNonQuery(args["sql"]).ToString();
                        else
                            result = "Unknown tool: " + call.FunctionName;
                    }
                    catch (Exception error)
                    {
                        result = "Tool error: " + error.Message;
                    }
                    outputs.Add(ResponseItem.CreateFunctionCallOutputItem(call.CallId, result));
                }
                if (outputs.Count == 0) break;
                if (thinking)
                {
                    PrintContent(response.OutputItems);
                    PrintContent(outputs);
                }
                response = await openai.Call(outputs, allowMoreTools: round < maxRounds);
                await SaveFiles(response);
            }
            PrintContent(response.OutputItems);
        }
    }

    private void PrintContent(IEnumerable<ResponseItem> items)
    {
        foreach (var item in items)
        {
            if (item is FunctionCallResponseItem fc)
            {
                Console.WriteLine($"--- Tool call: {fc.FunctionName} ---");
                Console.WriteLine($"Arguments: {fc.FunctionArguments}");
            }
            else if (item is FunctionCallOutputResponseItem fo)
            {
                Console.WriteLine($"--- Tool result ---");
                Console.WriteLine(fo.FunctionOutput);
                Console.WriteLine();
            }
            else if (item is CodeInterpreterCallResponseItem ci)
            {

                Console.WriteLine($"--- Executable code (python) ---");
                Console.WriteLine(ci.Code);

                foreach (var output in ci.Outputs)
                {
                    if (output is CodeInterpreterCallLogsOutput logs)
                    {
                        Console.WriteLine($"--- Code execution output ---");
                        Console.WriteLine(logs.Logs);
                        Console.WriteLine();
                    }
                    else if (output is CodeInterpreterCallImageOutput)
                    {
                        Console.WriteLine($"--- Code execution image ---");
                        Console.WriteLine();
                    }
                }
            }
            else if (item is MessageResponseItem msg)
            {
                foreach (var part in msg.Content)
                {
                    if (!string.IsNullOrWhiteSpace(part.Text))
                    {
                        Console.WriteLine(part.Text);
                    }
                }
            }
        }
    }

    private static async Task SaveFiles(ResponseResult response)
    {
        var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Plots"));
        var client = new OpenAI.OpenAIClient(CourseAI.CourseModels.OpenAIKey).GetContainerClient();

        async Task Save(string name, BinaryData bytes)
        {
            var path = Path.Combine(folder.FullName, $"{Guid.NewGuid():N}_{Path.GetFileName(name)}");
            await File.WriteAllBytesAsync(path, bytes.ToArray());
            Console.WriteLine($"Saved {path}");
        }

        foreach (var image in response.OutputItems.OfType<ImageGenerationCallResponseItem>())
            if (image.ImageResultBytes is not null) await Save("image.png", image.ImageResultBytes);

        var savedFiles = new HashSet<string>();
        foreach (var file in CourseAI.ResponsesMedia.GetFiles(response))
        {
            if (!savedFiles.Add(file.FileId)) continue;
            var bytes = await client.DownloadContainerFileAsync(file.ContainerId, file.FileId);
            await Save(file.Filename, bytes.Value);
        }

        foreach (var image in response.OutputItems.OfType<CodeInterpreterCallResponseItem>()
            .SelectMany(call => call.Outputs).OfType<CodeInterpreterCallImageOutput>())
        {
            var uri = image.ImageUri?.OriginalString;
            if (uri is not null && uri.StartsWith("data:image/png;base64,", StringComparison.OrdinalIgnoreCase))
                await Save("plot.png", BinaryData.FromBytes(Convert.FromBase64String(uri[(uri.IndexOf(',') + 1)..])));
        }
    }

    private static List<ResponseTool> CreateTools()
    {
        var noParamsSchema = BinaryData.FromString("""
            {
                "type":"object",
                "properties":{},
                "required":[],
                "additionalProperties":false
            }
            """);

        var tavilySchema = BinaryData.FromString("""
            {
                "type":"object",
                "properties":{"query":{"type":"string"}},
                "required":["query"],
                "additionalProperties":false
            }
            """);

        var sqlSchema = BinaryData.FromString("""
            {
                "type":"object",
                "properties":{"sql":{"type":"string"}},
                "required":["sql"],
                "additionalProperties":false
            }
            """);

        var getDateTool = ResponseTool.CreateFunctionTool(
            functionName: "GetDate",
            functionParameters: noParamsSchema,
            strictModeEnabled: true,
            functionDescription: "Get today's date");

        var getTimeTool = ResponseTool.CreateFunctionTool(
            functionName: "GetTime",
            functionParameters: noParamsSchema,
            strictModeEnabled: true,
            functionDescription: "Get the current time");

        var tavilyTool = ResponseTool.CreateFunctionTool(
            functionName: "TavilySearch",
            functionParameters: tavilySchema,
            strictModeEnabled: true,
            functionDescription: "Search the web and return results for a query");

        var getSchemaTool = ResponseTool.CreateFunctionTool(
            functionName: "GetSchema",
            functionParameters: noParamsSchema,
            strictModeEnabled: true,
            functionDescription: "Get the structure of the SQL database");

        var retrieveTableTool = ResponseTool.CreateFunctionTool(
            functionName: "RetrieveTable",
            functionParameters: sqlSchema,
            strictModeEnabled: true,
            functionDescription: "Run a SELECT query on the SQL database and return the result as JSON");

        var executeNonQueryTool = ResponseTool.CreateFunctionTool(
            functionName: "ExecuteNonQuery",
            functionParameters: sqlSchema,
            strictModeEnabled: true,
            functionDescription: "Run INSERT, UPDATE, or DELETE on the SQL database " +
            "and return the number of affected rows");

        var codeInterpreterTool = ResponseTool.CreateCodeInterpreterTool(
            new CodeInterpreterToolContainer(
                CodeInterpreterToolContainerConfiguration.CreateAutomaticContainerConfiguration(
                    Array.Empty<string>())));

        var imageGenerationTool = ResponseTool.CreateImageGenerationTool(model: CourseAI.CourseModels.Image);

        var webSearchTool = ResponseTool.CreateWebSearchTool();

        return new List<ResponseTool> {getDateTool, getTimeTool, tavilyTool, getSchemaTool, retrieveTableTool, executeNonQueryTool, codeInterpreterTool, imageGenerationTool, webSearchTool };
    }

}
