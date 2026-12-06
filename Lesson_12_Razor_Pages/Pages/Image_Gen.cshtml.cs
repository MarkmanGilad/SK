#pragma warning disable OPENAI001
using OpenAI.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.SemanticKernel;
using DotNetEnv;
#pragma warning disable SKEXP0010
#pragma warning disable SKEXP0001 

namespace Lesson_12_Razor_Pages.Pages
{
    public class Image_GenModel : PageModel
    {
        [BindProperty]
        public string UserPrompt { get; set; } = string.Empty;

        [BindProperty]
        public string ImageSize { get; set; } = "1024x1024";

        [BindProperty]
        public string Quality { get; set; } = "hd";

        [BindProperty]
        public string Style { get; set; } = "vivid";

        public string? GeneratedImagePath { get; set; }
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
                ErrorMessage = "Please enter a description for the image you want to generate.";
                return Page();
            }

            try
            {
                IsGenerating = true;

                var prompt = $"{UserPrompt}. Style: {Style}. Target dimensions: {ImageSize}. Quality: {Quality}.";
                var size = ImageSize switch
                {
                    "1536x1024" => ImageGenerationToolSize.W1536xH1024,
                    "1024x1536" => ImageGenerationToolSize.W1024xH1536,
                    _ => ImageGenerationToolSize.W1024xH1024
                };
                var png = CourseAI.CourseModels.UseClaude
                    ? await CourseAI.ClaudeFiles.DrawPng(prompt)
                    : await CourseAI.ResponsesMedia.GenerateImage(prompt, ResponseTool.CreateImageGenerationTool(
                        model: CourseAI.CourseModels.Image, size: size, quality: Quality == "hd" ? "high" : "medium"));
                string fileName = $"generated_image_{Guid.NewGuid():N}.png";
                string fullPath = Path.Combine("wwwroot", "images", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
                await System.IO.File.WriteAllBytesAsync(fullPath, png);

                // Set path for display (relative to wwwroot)
                GeneratedImagePath = $"/images/{fileName}";
                SuccessMessage = $"Image generated successfully! Prompt: \"{UserPrompt}\"";

                IsGenerating = false;
            }
            catch (Exception ex)
            {
                IsGenerating = false;
                ErrorMessage = $"Error generating image: {ex.Message}";
            }

            return Page();
        }
    }
}
