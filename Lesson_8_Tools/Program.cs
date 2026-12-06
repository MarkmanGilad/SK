using CourseAI;

if (CourseModels.UseClaude) await ClaudeTools.Run(args);
else if (args.Contains("--one-step"))
{
    if (CourseModels.Provider == "gpt") await new Tools1_GPT().Run();
    else await new Tools1_Gemini().Run();
}
else if (args.Contains("--multi-step"))
{
    if (CourseModels.Provider == "gpt") await new Tools2_GPT().Run();
    else await new Tools2_Gemini().Run();
}
else if (CourseModels.Provider == "gpt") await new Tools3_GPT().Run();
else await new Tools3_Gemini().Run();
