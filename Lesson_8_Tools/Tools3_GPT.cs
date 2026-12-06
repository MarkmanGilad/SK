#pragma warning disable OPENAI001
using OpenAI.Responses;

public class Tools3_GPT
{
    public async Task Run()
    {
        var systemPrompt = """
                You may call tools when needed.
                Use GetDate to get today's date.
                Use GetTime to get the current time.
                """;

        var tools = new DateTimeTools();

        var noParamsSchema = BinaryData.FromString("""
            { "type":"object", "properties":{}, "required":[], "additionalProperties":false }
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

        var openai = new OpenAI_Tools(
            model: CourseAI.CourseModels.Gpt,
            systemPrompt: systemPrompt,
            tools: new List<ResponseTool> { getDateTool, getTimeTool });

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
                if (call.FunctionName == "GetDate")
                    result = tools.GetDate();
                else if (call.FunctionName == "GetTime")
                    result = tools.GetTime();
                else
                    result = "Unknown tool: " + call.FunctionName;
                outputs.Add(ResponseItem.CreateFunctionCallOutputItem(call.CallId, result));
            }
            if (outputs.Count == 0) break;
            response = await openai.Call(outputs, allowMoreTools: round < maxRounds);
        }
        Console.WriteLine(response.GetOutputText());
    }
}
