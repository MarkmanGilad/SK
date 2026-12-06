using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel;
using DotNetEnv;
using System.Runtime;
using System.ComponentModel;
#pragma warning disable SKEXP0050

namespace Lesson_12_Razor_Pages.Pages
{
    public class ChatModel : PageModel
    {
        [BindProperty]
        public string UserMessage { get; set; }
        public ChatHistory History{ get; set; } = new();
        public string Direction { get; set; } = "ltr";

        public void OnGet()
        {
            LoadHistoryFromSession();
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("direction")))
            {
                Direction = "ltr";
            }
            else
            {
                Direction = HttpContext.Session.GetString("direction");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            LoadHistoryFromSession();
            Env.NoClobber().TraversePath().Load();
            History.AddUserMessage(UserMessage);
            History.AddAssistantMessage(await PageChat.Answer(History, search: true));
            SaveHistoryToSession();
            return Page();
        }

        private class ChatMessage
        {
            public string Role { get; set; }
            public string Message { get; set; }
        }

        private void SaveHistoryToSession()
        {
            var list = new List<ChatMessage>();
            foreach (var msg in History)
            {
                list.Add(new ChatMessage { Role = msg.Role.ToString(), Message = msg.Content });
            }
            var result = System.Text.Json.JsonSerializer.Serialize(list);
            HttpContext.Session.SetString("History", result);
        }

        private void LoadHistoryFromSession()
        {
            var json = HttpContext.Session.GetString("History");
            string system_prompt = """
                You are a helpful assistant. 
                Use TavilySearch when you need fresh info and cite links.
                """;
            if (string.IsNullOrEmpty(json))
            {
                History.AddSystemMessage(system_prompt);
                return;
            }

            var list = System.Text.Json.JsonSerializer.Deserialize<List<ChatMessage>>(json);
            foreach (var item in list)
            {
                if (item.Role.Equals("user", StringComparison.OrdinalIgnoreCase))
                    History.AddUserMessage(item.Message);
                else if (item.Role.Equals("system", StringComparison.OrdinalIgnoreCase))
                    History.AddSystemMessage(item.Message);
                else
                    History.AddAssistantMessage(item.Message);
            }
            
        }

        public IActionResult OnPostToggleDirection()
        {
            Direction = HttpContext.Session.GetString("direction") ?? "ltr";
            Direction = Direction == "ltr" ? "rtl" : "ltr";
            HttpContext.Session.SetString("direction", Direction);
            LoadHistoryFromSession();
            return Page();
        }



    }
}
