using CourseAI;

switch (CourseModels.Provider)
{
    case "claude": await ClaudeExample.Run(); break;
    case "gpt": await GptExample.Run(); break;
    default: await GeminiExample.Run(); break;
}
