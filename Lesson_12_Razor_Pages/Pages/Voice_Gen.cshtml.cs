using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.SemanticKernel;
using DotNetEnv;
#pragma warning disable SKEXP0010
#pragma warning disable SKEXP0001

namespace Lesson_12_Razor_Pages.Pages
{
    public class Voice_GenModel : PageModel
    {
        [BindProperty]
        public string UserPrompt { get; set; } = string.Empty;

        [BindProperty]
        public string Voice { get; set; } = "Kore";


        [BindProperty]
        public float Speed { get; set; } = 1.0f;

        public string? GeneratedAudioPath { get; set; }
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }
        public bool IsGenerating { get; set; }

        public void OnGet()
        {
            // Initialize default values if needed
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(UserPrompt))
            {
                ErrorMessage = "Please enter text to convert to voice.";
                return Page();
            }

            try
            {
                IsGenerating = true;

                var narration = UserPrompt;
                if (CourseAI.CourseModels.UseClaude)
                    narration = await new CourseAI.ClaudeChat("Prepare this text for reading aloud. Retain its language and meaning. Return only the narration.").Call(narration);
                var renderer = new Google_Voice(outputFolder: Path.Combine("wwwroot", "audio"));
                var fileName = $"generated_voice_{Guid.NewGuid():N}.wav";
                await renderer.GenerateVoiceAsync(narration, fileName, Voice, $"Speak at {Speed}x normal speed.");
                GeneratedAudioPath = $"/audio/{fileName}";
                SuccessMessage = $"Audio generated successfully! Prompt: \"{UserPrompt}\"";
                IsGenerating = false;
            }
            catch (Exception ex)
            {
                IsGenerating = false;
                ErrorMessage = $"Error generating audio: {ex.Message}";
            }

            return Page();
        }
    }
}
