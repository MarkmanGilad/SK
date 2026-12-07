#pragma warning disable OPENAI001
using OpenAI.Responses;
using System.Text.Json;

public class Tools_GPT_Thinking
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

        var noParamsSchema = BinaryData.FromString("""
            {
                "type":"object", 
                "properties":{}, 
                "required":[], 
                "additionalProperties":false 
            }
            """);

        var tavilySchema = BinaryData.FromString(
            """
            { 
                "type":"object", 
                "properties":{"query":{"type":"string"}}, 
                "required":["query"], 
                "additionalProperties":false 
            }
            """);

        var sqlSchema = BinaryData.FromString(
            """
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
            functionDescription: "Get today's date"
            );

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
            functionDescription: "Run INSERT, UPDATE, or DELETE on the SQL database and return the number of affected rows");

        var openai = new OpenAI_Tools(
            model: ModelSettings.Gpt,
            systemPrompt: systemPrompt,
            tools: new List<ResponseTool>
            {
                getDateTool,
                getTimeTool,
                tavilyTool,
                getSchemaTool,
                retrieveTableTool,
                executeNonQueryTool
            });

        while (true)
        {
            Console.Write("Ask your question: ");
            var message = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(message)) return;

            const int maxRounds = 5;
            var response = await openai.Call(message);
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
                    Console.WriteLine($"Tool: {call.FunctionName} -> {result}");
                    outputs.Add(ResponseItem.CreateFunctionCallOutputItem(call.CallId, result));
                }
                if (outputs.Count == 0) break;
                response = await openai.Call(outputs, allowMoreTools: round < maxRounds);
            }
            Console.WriteLine(response.GetOutputText());
        }
    }
}
