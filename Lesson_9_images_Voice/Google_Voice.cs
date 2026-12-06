using Google.GenAI;
using Google.GenAI.Types;
using DotNetEnv;

public class Google_Voice
{
    private readonly Client _client;
    private readonly string _audioFolder;
    private string Model;

    public Google_Voice(string model = "gemini-3.8-flash-tts", string? outputFolder = null)
    {
        Env.NoClobber().TraversePath().Load();

        var apiKey = CourseAI.CourseModels.GeminiKey;
        _client = new Client(apiKey: apiKey);
        _audioFolder = outputFolder ?? Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Audio");
        Model = model;
    }

    public async Task<byte[]> GenerateVoiceAsync(
        string prompt, string fileName = "generated.wav", string voiceName = "Kore", string? style = null)
    {
        var config = new GenerateContentConfig
        {
            ResponseModalities = new List<string> { "AUDIO" },
            SpeechConfig = new SpeechConfig
            {
                VoiceConfig = new VoiceConfig
                {
                    PrebuiltVoiceConfig = new PrebuiltVoiceConfig
                    {
                        VoiceName = voiceName
                    }
                }
            }
        };
        var transcript = new Content { Role = "user", Parts = [new Part {
            Text = prompt, SpeechMetadata = style is null ? null : new SpeechMetadata { Style = style }
        }] };
        var response = await _client.Models.GenerateContentAsync(Model, new List<Content> { transcript }, config);
        var audio = response.Candidates?.SelectMany(c => c.Content?.Parts ?? [])
            .Select(part => part.InlineData).FirstOrDefault(data => data?.MimeType?.StartsWith("audio/") == true);
        byte[] audioBytes = audio?.Data ?? throw new InvalidOperationException("Gemini returned no audio.");
        if (!audioBytes.AsSpan().StartsWith("RIFF"u8)) throw new InvalidDataException("Expected a WAV file from Gemini TTS.");

        string savePath = Path.Combine(_audioFolder, fileName);
        Directory.CreateDirectory(_audioFolder);
        await System.IO.File.WriteAllBytesAsync(savePath, audioBytes);

        Console.WriteLine($"Generated: {Path.GetFullPath(savePath)}");
        return audioBytes;
    }

}
