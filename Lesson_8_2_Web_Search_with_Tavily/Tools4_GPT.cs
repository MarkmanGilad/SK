#pragma warning disable OPENAI001
using OpenAI.Responses;
using System.Text.Json;

public class Tools4_GPT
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

        var openai = new OpenAI_Tools(
            model: ModelSettings.Gpt,
            systemPrompt: systemPrompt,
            tools: new List<ResponseTool> { getDateTool, getTimeTool, tavilyTool });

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
            response = await openai.Call(outputs, allowMoreTools: round < maxRounds);
        }
        Console.WriteLine(response.GetOutputText());
    }
}
