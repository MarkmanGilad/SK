#pragma warning disable OPENAI001
using OpenAI.Responses;
using System.Text.Json;

public class RagChat
{
    private readonly PineconeClient _pineconeClient = new();
    private readonly OpenAI_Tools _openai;

    public RagChat()
    {
        var systemPrompt = """
            You answer questions only from the indexed documents.
            Use PineconeSearch when you need to search the documents.
            If the answer is not found in the documents, say:
            "I don't have information about that in the documents."
            """;

        var pineconeSchema = BinaryData.FromString("""
            {
                "type":"object",
                "properties":{
                    "question":{"type":"string"}
                },
                "required":["question"],
                "additionalProperties":false
            }
            """);

        var pineconeTool = ResponseTool.CreateFunctionTool(
            functionName: "PineconeSearch",
            functionParameters: pineconeSchema,
            strictModeEnabled: true,
            functionDescription: "Search the Pinecone vector database and return relevant document chunks");

        _openai = new OpenAI_Tools(
            model: CourseAI.CourseModels.Gpt,
            systemPrompt: systemPrompt,
            tools: new List<ResponseTool> { pineconeTool });
    }

    public async Task<string> GetAnswer(string question)
    {
        const int maxRounds = 5;
        var response = await _openai.Call(question);
        for (int round = 1; round <= maxRounds; round++)
        {
            var outputs = new List<ResponseItem>();
            foreach (var item in response.OutputItems)
            {
                if (item is not FunctionCallResponseItem call) continue;
                string result = "Unknown tool: " + call.FunctionName;
                if (call.FunctionName == "PineconeSearch")
                {
                    string query = call.FunctionArguments.ToObjectFromJson<Dictionary<string, string>>()!["question"];
                    result = string.Join("\n\n", await _pineconeClient.Search(query, 4));
                }
                outputs.Add(ResponseItem.CreateFunctionCallOutputItem(call.CallId, result));
            }
            if (outputs.Count == 0) break;
            response = await _openai.Call(outputs, allowMoreTools: round < maxRounds);
        }
        return response.GetOutputText();
    }
}
