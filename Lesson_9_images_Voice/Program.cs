Console.Write("Enter the text to read or the image description: ");
var prompt = Console.ReadLine();
if (string.IsNullOrWhiteSpace(prompt)) return;

// Speech (Gemini synthesizes the WAV for each narrator)
// await GptMedia.Voice(prompt);
await GeminiMedia.Voice(prompt);
// await ClaudeMedia.Voice(prompt);

// Image
// await GptMedia.Image(prompt);
// await GeminiMedia.Image(prompt);
// await ClaudeMedia.Image(prompt);
