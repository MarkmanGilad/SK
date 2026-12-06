using DotNetEnv;

internal static class ModelSettings
{
    // Read .env from this folder or a parent folder, including the solution folder.
    static ModelSettings() => Env.NoClobber().TraversePath().Load();

    public static string OpenAIKey => Key("OPENAI_API_KEY", "OpenAIKey");

    private static string Key(params string[] names)
    {
        foreach (string name in names)
        {
            string? value = Environment.GetEnvironmentVariable(name);
            if (!string.IsNullOrWhiteSpace(value)) return value;
        }
        throw new InvalidOperationException($"Set {names[0]} in the environment or the solution's .env file.");
    }
}
