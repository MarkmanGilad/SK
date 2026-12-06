using DotNetEnv;

namespace CourseAI;

public static class CourseModels
{
    static CourseModels() => Env.NoClobber().TraversePath().Load();

    public static string Provider
    {
        get
        {
            foreach (var argument in Environment.GetCommandLineArgs())
            {
                if (argument == "--gpt") return "gpt";
                if (argument == "--claude") return "claude";
                if (argument == "--gemini") return "gemini";
            }
            return Environment.GetEnvironmentVariable("COURSE_PROVIDER")?.ToLowerInvariant() ?? "";
        }
    }
    public static bool UseClaude => Provider == "claude";
    public static string Claude => Environment.GetEnvironmentVariable("ANTHROPIC_MODEL") ?? "claude-sonnet-5-5";
    public static string Gpt => Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-5.4-mini";
    public static string Image => Environment.GetEnvironmentVariable("OPENAI_IMAGE_MODEL") ?? "gpt-image-2.6-flare";
    public static string Gemini => Environment.GetEnvironmentVariable("GEMINI_MODEL") ?? "gemini-3.8-flash";
    public static string OpenAIKey => Key("OPENAI_API_KEY", "OpenAIKey");
    public static string GeminiKey => Key("GOOGLE_API_KEY", "GEMINI_API_KEY", "GeminiAPIKey");
    public static string ClaudeKey => Key("ANTHROPIC_API_KEY");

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
