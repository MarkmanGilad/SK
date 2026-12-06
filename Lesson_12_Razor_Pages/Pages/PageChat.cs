#pragma warning disable OPENAI001
using Anthropic;
using CourseAI;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel.ChatCompletion;
using OpenAI;

namespace Lesson_12_Razor_Pages.Pages;

internal static class PageChat
{
    public static async Task<string> Answer(ChatHistory history, bool search = false)
    {
        using IChatClient client = CourseModels.UseClaude
            ? new AnthropicClient { ApiKey = CourseModels.ClaudeKey }.AsIChatClient(CourseModels.Claude)
            : new OpenAIClient(CourseModels.OpenAIKey).GetResponsesClient().AsIChatClient(CourseModels.Gpt);
        var agent = search ? new FunctionInvokingChatClient(client) : client;
        var options = new ChatOptions();
        if (search) options.Tools = [AIFunctionFactory.Create(new TavilySearch().Search, "TavilySearch")];
        var messages = history.Select(m => new ChatMessage(new ChatRole(m.Role.Label), m.Content ?? "")).ToList();
        return (await agent.GetResponseAsync(messages, options)).Text;
    }
}
