using System.Text.Json;

public static class Claude_example
{
    public static async Task Run()
    {
        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var chat = new CourseAI.ClaudeChat();
        var userMessage = "List the 20 countries with the highest population and the population number.";

        #region A) No schema - plain text output
        var oa = await chat.Call(userMessage, null);
        Console.WriteLine("\nA) No schema (text):");
        Console.WriteLine(oa);
        #endregion

        #region B) Schema in prompt only (not strict)
        var ob = await chat.Call(userMessage + " Answer as JSON array like with name and population.", null);
            //" answer as JSON array like [{\"name\":\"...\",\"population\":123}].");
        Console.WriteLine("\nB) Schema in prompt only (not strict):");
        Console.WriteLine(ob);

        try
        {
            var obParsed = JsonSerializer.Deserialize<List<Country>>(ob, jsonOptions);
            if (obParsed == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Prompt structure error (B): response could not be deserialized to List<Country>.");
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
            Console.WriteLine($"Prompt structure error (B): invalid JSON format. {ex.Message}");
            Console.ResetColor();
        }
        #endregion


        #region C) Strict schema (string)
        var schema = """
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

        var oc = await chat.Call(userMessage, schema);
        Console.WriteLine("\nC) Strict schema (string):");
        Console.WriteLine(JsonSerializer.Serialize(JsonDocument.Parse(oc).RootElement, new JsonSerializerOptions { WriteIndented = true }));

        try
        {
            var ocParsed = JsonSerializer.Deserialize<CountriesResponse>(oc, jsonOptions);
            if (ocParsed?.Countries == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Prompt structure error (C): response could not be deserialized to CountriesResponse.");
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
            Console.WriteLine($"Prompt structure error (C): invalid JSON format. {ex.Message}");
            Console.ResetColor();
        }
    }
        #endregion
}
