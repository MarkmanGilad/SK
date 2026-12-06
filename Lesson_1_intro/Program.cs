using CourseAI;
using Lesson_1_intro;

if (args.Contains("--tokens"))
{
    if (CourseModels.UseClaude) await ClaudeIntro.CountTokens();
    else new Tokens().RunDemo();
    return;
}
if (CourseModels.UseClaude)
{
    Console.Write("You (Claude) >> ");
    var prompt = Console.ReadLine() ?? "";
    Console.WriteLine(args.Contains("--http") ? await ClaudeIntro.Http(prompt) : await new ClaudeChat().Call(prompt));
}
else if (CourseModels.Provider == "gpt")
    Console.WriteLine(args.Contains("--http") ? await OpenAI_Http.Call() : await OpenAI_SDK_Response.Call());
else Console.WriteLine(args.Contains("--http") ? await Gemini_Http.Call() : await Gemini_SDK.Call());
