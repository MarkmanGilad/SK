using System.Text.Json;

public class Tools1_GPT
{
    public async Task Run()
    {
        var systemPrompt = """
                Always reply with JSON only:
                {
                  "thought": "why you chose the action",
                  "action": "GetDate" or "FinalAnswer",
                  "input": "" // empty for GetDate, or the final answer text for FinalAnswer
                }

                If you need today's date to answer, set Action="GetDate" and leave Input empty.
                If you can answer without tools, set Action="FinalAnswer" and put the full answer in Input.
            """;

        var stepSchema = """
            {
              "type": "object",
              "properties": {
                "thought": { "type": "string" },
                "action": { "type": "string", "enum": ["GetDate", "FinalAnswer"] },
                "input": { "type": "string" }
              },
              "required": ["thought", "action", "input"],
              "additionalProperties": false
            }
            """;

        var tools = new DateTimeTools();
        Func<string, string?, Task<string>> call = CourseAI.CourseModels.UseClaude
            ? new CourseAI.ClaudeChat(systemPrompt).Call
            : new OpenAI_SDK_Response(model: CourseAI.CourseModels.Gpt, systemPrompt: systemPrompt).Call;
        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        Console.Write("Ask your question: ");
        var userQuestion = Console.ReadLine();

        var stepJson = await call(userQuestion, stepSchema);
        var step = JsonSerializer.Deserialize<AgentStep>(stepJson, jsonOptions);

        if (step is null) return;

        if (step.Action == "FinalAnswer")
        {
            Console.WriteLine(step.Input);
            return;
        }

        if (step.Action == "GetDate")
        {
            var toolResult = tools.GetDate();
            var message = $"Tool result: {toolResult}. Now return FinalAnswer with the result.";
            var finalJson = await call(message, stepSchema);

            var finalStep = JsonSerializer.Deserialize<AgentStep>(finalJson, jsonOptions);

            Console.WriteLine(finalStep.Input);
        }
    }
}

