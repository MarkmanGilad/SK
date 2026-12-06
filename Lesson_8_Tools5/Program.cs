using CourseAI;

if (CourseModels.UseClaude) await ClaudeTools.Run(args);
else if (CourseModels.Provider != "gemini") await new Tools_GPT_Thinking().Run();
else await new Tools_Gemini_Thinking().Run();
