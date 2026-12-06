using Google.GenAI;
using System.Text.Json;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

public static class OpenAI_example
{
    public static async Task Run()
    {
        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        Func<string, string?, Task<string>> call = CourseAI.CourseModels.UseClaude
            ? new CourseAI.ClaudeChat().Call
            : new OpenAI_SDK_Response(CourseAI.CourseModels.Gpt).Call;
        var userMessage = "List the 20 countries with the highest population and the population number.";

        #region A) No schema - plain text output
        var oa = await call(userMessage, null);
        Console.WriteLine("\nOA) No schema (text):");
        Console.WriteLine(oa);
        #endregion
        
        #region B) Schema in prompt only (not strict)
        var ob = await call(userMessage + "answer as JSON array like with name and population.", null);
            //" answer as JSON array like [{\"name\":\"...\",\"population\":123}].");
        Console.WriteLine("\nOB) Schema in prompt only (not strict):");
        Console.WriteLine(ob);

        try
        {
            var obParsed = JsonSerializer.Deserialize<List<Country>>(ob, jsonOptions);
            if (obParsed == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Prompt structure error (OB): response could not be deserialized to List<Country>.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"OB parsed count: {obParsed.Count}");
            }
        }
        catch (JsonException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Prompt structure error (OB): invalid JSON format. {ex.Message}");
            Console.ResetColor();
        }
        #endregion
        

        #region C) Strict schema (string)
        var strictSchemaOpenAI = """
            {
                "type": "object",
                "properties": {
                    "countries": {
                        "type": "array",
                        "items": {
                            "type": "object",
                            "properties": {
                                "name": { "type": "string" },
                                "population": { "type": "number" }
                            },
                            "required": ["name", "population"],
                            "additionalProperties": false
                        }
                    }
                },
                "required": ["countries"],
                "additionalProperties": false
            }
            """;

        var oc = await call(userMessage, strictSchemaOpenAI);
        Console.WriteLine("\nOC) Strict schema (string):");
        Console.WriteLine(JsonSerializer.Serialize(JsonDocument.Parse(oc).RootElement, new JsonSerializerOptions { WriteIndented = true }));

        try
        {
            var ocParsed = JsonSerializer.Deserialize<CountriesResponse>(oc, jsonOptions);
            if (ocParsed?.Countries == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Prompt structure error (OC): response could not be deserialized to CountriesResponse.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"OC parsed count: {ocParsed.Countries.Count}");
            }
        }
        catch (JsonException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Prompt structure error (OC): invalid JSON format. {ex.Message}");
            Console.ResetColor();
        }
    }
        #endregion
}
