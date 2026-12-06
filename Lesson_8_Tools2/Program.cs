using CourseAI;

if (CourseModels.UseClaude) await ClaudeTools.Run(args);
else if (CourseModels.Provider != "gemini") await new Tools4_GPT().Run();
else await new Tools4_Gemini().Run();
