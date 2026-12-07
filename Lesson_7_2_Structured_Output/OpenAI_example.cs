using System.Text.Json;

public static class OpenAI_example
{
    public static async Task Run()
    {
        var chat = new OpenAI_SDK_Response(ModelSettings.Gpt);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        const string question = "List the 20 countries with the highest population. Give each population as a whole number.";

        // A. Read a normal text answer.
        string text = await chat.Call(question, null);
        Console.WriteLine(text);

        // B. Ask for a JSON array in the prompt. The model can still add extra text.
        string json = await chat.Call(question + " Return only a JSON array with name and population.", null);
        Console.WriteLine(json);
        try
        {
            var countries = JsonSerializer.Deserialize<List<Country>>(json, options);
            if (countries != null) Console.WriteLine($"Countries in the array: {countries.Count}");
        }
        catch (JsonException)
        {
            Console.WriteLine("The answer could not be read as a JSON array of countries.");
        }

        // C. Send the schema with the request. Read the answer just as in lesson 7.1.
        string schema = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "countries.schema.json"));
        string countriesJson = await chat.Call(question, schema);
        Console.WriteLine(countriesJson);
        var result = JsonSerializer.Deserialize<CountriesResponse>(countriesJson, options)!;
        foreach (var country in result.Countries)
            Console.WriteLine($"{country.Name}: {country.Population:N0}");
    }
}
