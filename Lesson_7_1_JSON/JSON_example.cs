using System.Text.Json;

public static class JSON_example
{
    public static void Run()
    {
        // Serialize one C# object, then a list. Notice the braces and square brackets.
        var daniel = new Student { Name = "Daniel", Grade = 95, Subject = "Math" };
        var maya = new Student { Name = "Maya", Grade = 88, Subject = "CS" };
        Console.WriteLine(JsonSerializer.Serialize(daniel));
        var students = new List<Student> { daniel, maya };
        Console.WriteLine(JsonSerializer.Serialize(students));

        // The files use "name". This option maps it to the C# property Name.
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var folder = AppContext.BaseDirectory;

        // Read one object from student.json. Compare its fields with schema.json.
        string json = File.ReadAllText(Path.Combine(folder, "student.json"));
        var student = JsonSerializer.Deserialize<Student>(json, options)!;
        Console.WriteLine(student);

        // Read an array from list.json and use each item as a Student.
        string listJson = File.ReadAllText(Path.Combine(folder, "list.json"));
        var classList = JsonSerializer.Deserialize<List<Student>>(listJson, options)!;
        foreach (var member in classList)
            Console.WriteLine(member);

        // Here the array is inside an object. Lesson 7.2 reads the same shape from an API.
        string countriesJson = File.ReadAllText(Path.Combine(folder, "countries.json"));
        var result = JsonSerializer.Deserialize<CountriesResponse>(countriesJson, options)!;
        foreach (var country in result.Countries)
            Console.WriteLine($"{country.Name}: {country.Population:N0}");
    }
}
