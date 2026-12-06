using CourseAI;

if (CourseModels.UseClaude) await ClaudeTools.Run(args);
else if (CourseModels.Provider != "gemini") await new GPT_server_tools().Run();
else await new Gemini_server_tools().Run();
