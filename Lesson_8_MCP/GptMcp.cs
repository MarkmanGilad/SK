using CourseAI;
using OpenAI.Responses;

internal static class GptMcp
{
    public static async Task Ask(Uri server, string tool, string question)
    {
        var client = new ResponsesClient(CourseModels.OpenAIKey);
        var request = new CreateResponseOptions { Model = CourseModels.Gpt };
        request.Instructions = "Search the supplied documentation and include the source link.";
        request.InputItems.Add(ResponseItem.CreateUserMessageItem(question));
        request.Tools.Add(ResponseTool.CreateMcpTool("docs", server,
            allowedTools: new McpToolFilter { ToolNames = { tool } },
            toolCallApprovalPolicy: DefaultMcpToolCallApprovalPolicy.NeverRequireApproval));

        ResponseResult answer = await client.CreateResponseAsync(request);
        foreach (var item in answer.OutputItems)
        {
            if (item is McpToolCallItem call)
                Console.WriteLine($"MCP: {call.ServerLabel} / {call.ToolName}");
        }
        Console.WriteLine(answer.GetOutputText());
    }
}
