using System.Text.Json;

public class Tools2_GPT
{
    public async Task Run()
    {
        var systemPrompt = """
                Always reply with JSON only:
                {
                  "Thought": "why you chose the action",
                  "Action": "GetDate" or "GetTime" or "FinalAnswer",
                  "Input": "" // empty for tool calls, or the final answer text for FinalAnswer
                }

                If you need today's date, use GetDate.
                If you need the current time, use GetTime.
                After a tool result is provided, return FinalAnswer with the result.
            """;

        var stepSchema = """
            {
              "type": "object",
              "properties": {
                "thought": { "type": "string" },
                "action": { "type": "string", "enum": ["GetDate", "GetTime", "FinalAnswer"] },
                "input": { "type": "string" }
              },
              "required": ["thought", "action", "input"],
              "additionalProperties": false
            }
            """;

        Func<string, string?, Task<string>> call = CourseAI.CourseModels.UseClaude
            ? new CourseAI.ClaudeChat(systemPrompt).Call
            : new OpenAI_SDK_Response(model: CourseAI.CourseModels.Gpt, systemPrompt: systemPrompt).Call;
        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var tools = new DateTimeTools();

        Console.Write("Ask your question: ");
        var userQuestion = Console.ReadLine();
        
        var message = userQuestion;

        const int maxSteps = 5;

        for (int i = 0; i < maxSteps; i++)
        {
            if (i == maxSteps - 1)
                message += "\nThis is the final round. Return FinalAnswer using the results above.";

            var stepJson = await call(message, stepSchema);
            var step = JsonSerializer.Deserialize<AgentStep>(stepJson, jsonOptions);
            if (step is null) return;

            if (step.Action == "FinalAnswer")
            {
                Console.WriteLine(step.Input);
                return;
            }

            if (i == maxSteps - 1) break;
            if (step.Action == "GetDate")
                message = "Tool result: " + tools.GetDate();
            else if (step.Action == "GetTime")
                message = "Tool result: " + tools.GetTime();
            else
                message = "Unknown action. Choose GetDate, GetTime or FinalAnswer.";
        }

        Console.WriteLine("Max iterations reached without FinalAnswer.");
    }
}
