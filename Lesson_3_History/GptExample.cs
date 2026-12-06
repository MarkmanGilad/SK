using CourseAI;

internal static class GptExample
{
    public static async Task Run()
    {
        var chat = new OpenAI_SDK_Response(CourseModels.Gpt);
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;
            Console.WriteLine(await chat.Call(question));
        }
    }

    public static async Task RunWithServerHistory()
    {
        var chat = new OpenAI_SDK_Response_srv(CourseModels.Gpt);
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;
            Console.WriteLine(await chat.Call(question));
        }
    }
}
