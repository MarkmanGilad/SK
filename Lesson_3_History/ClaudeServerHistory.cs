using Anthropic;
using Anthropic.Models.Beta.Messages;
using CourseAI;

internal static class ClaudeServerHistory
{
    public static async Task Run()
    {
        var client = new AnthropicClient { ApiKey = CourseModels.ClaudeKey };
        string? previousId = null;
        while (true)
        {
            Console.Write("You >> ");
            var question = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(question)) return;

            var reply = await client.Beta.Messages.Create(new MessageCreateParams
            {
                Model = CourseModels.Claude,
                MaxTokens = 512,
                Betas = ["message-threads-2026-08-12"],
                Thread = previousId == null
                    ? new BetaThreadCreateParams()
                    : new BetaThreadContinueParams { PreviousMessageID = previousId },
                Messages = [new BetaUserMessageParam { Content = question }]
            });
            previousId = reply.ID;
            foreach (var block in reply.Content)
                if (block.TryPickText(out var text)) Console.WriteLine(text.Text);
        }
    }
}
