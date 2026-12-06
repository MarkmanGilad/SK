using System.Text.Json;
using Google.GenAI.Types;

public class Tools2_Gemini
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

        var stepSchema = new Schema
        {
            Type = Google.GenAI.Types.Type.Object,
            Properties = new Dictionary<string, Schema>
            {
                ["thought"] = new() { Type = Google.GenAI.Types.Type.String },
                ["action"] = new()
                {
                    Type = Google.GenAI.Types.Type.String,
                    Enum = new List<string> { "GetDate", "GetTime", "FinalAnswer" }
                },
                ["input"] = new() { Type = Google.GenAI.Types.Type.String }
            },
            Required = new List<string> { "thought", "action", "input" }
        };

        var gemini = new Gemini_SDK(model: CourseAI.CourseModels.Gemini, systemPrompt: systemPrompt);
        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var tools = new DateTimeTools();

        Console.Write("Ask your question: ");
        var userQuestion = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(userQuestion)) return;

        var message = userQuestion;
        const int maxSteps = 5;

        for (int i = 0; i < maxSteps; i++)
        {
            if (i == maxSteps - 1)
                message += "\nThis is the final round. Return FinalAnswer using the results above.";

            var stepJson = await gemini.Call(message, stepSchema);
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
