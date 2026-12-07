using OpenAI.Responses;

internal static class GptMcp
{
    public static async Task<string> Ask(Uri server, string tool, string question)
    {
        var client = new ResponsesClient(ModelSettings.OpenAIKey);
        var request = new CreateResponseOptions { Model = ModelSettings.Gpt };
        request.Instructions = "Use the supplied MCP tool. Report a tool failure instead of guessing.";
        request.InputItems.Add(ResponseItem.CreateUserMessageItem(question));
        request.Tools.Add(ResponseTool.CreateMcpTool("activity", server,
            allowedTools: new McpToolFilter { ToolNames = { tool } },
            toolCallApprovalPolicy: DefaultMcpToolCallApprovalPolicy.NeverRequireApproval));

        ResponseResult answer = await client.CreateResponseAsync(request);
        foreach (var item in answer.OutputItems)
        {
            if (item is McpToolCallItem call)
                Console.WriteLine($"MCP: {call.ServerLabel} / {call.ToolName}");
        }
        return answer.GetOutputText();
    }
}
