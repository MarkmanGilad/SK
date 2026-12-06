internal static class GeminiExample
{
    public static async Task Run()
    {
        var chat = new Gemini_SDK(ModelSettings.Gemini);
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;
            Console.WriteLine(await chat.Call(question));
        }
    }
}
