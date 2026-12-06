using Anthropic;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

// The model runs Python on Anthropic's server. The C# application only uploads and downloads files.
public static class ClaudeFiles
{
    public static async Task<byte[]> DrawPng(string prompt, string? sourcePath = null)
    {
        var client = new AnthropicClient { ApiKey = ModelSettings.ClaudeKey };
        var input = new List<BetaContentBlockParam>();
        string? sourceId = null;
        try
        {
            if (sourcePath is not null)
            {
                await using var stream = File.OpenRead(sourcePath);
                var upload = await client.Files.Upload(new() {
                    File = new BinaryContent { Stream = stream, FileName = Path.GetFileName(sourcePath) }
                });
                sourceId = upload.ID;
                input.Add(new BetaContainerUploadBlockParam { FileID = sourceId });
            }
            input.Add(new BetaTextBlockParam {
                Text = prompt + "\nUse matplotlib or Pillow. Copy the finished PNG into $OUTPUT_DIR in the same bash call."
            });
            var conversation = new List<BetaMessageParam> { new BetaUserMessageParam { Content = input } };
            string? container = null;
            for (int step = 0; step < 5; step++)
            {
                var reply = await client.Beta.Messages.Create(new MessageCreateParams {
                    Model = ModelSettings.Claude,
                    MaxTokens = 4096,
                    Messages = conversation,
                    Tools = [new BetaCodeExecutionTool20250825()],
                    Container = container is null ? null : new Container(container),
                    Betas = ["files-api-2025-04-14"]
                });
                // The execution result contains file IDs. Download the file and check its PNG signature.
                foreach (var part in reply.Content)
                {
                    if (part.Value is not BetaBashCodeExecutionToolResultBlock tool ||
                        tool.Content.Value is not BetaBashCodeExecutionResultBlock result) continue;
                    foreach (var file in result.Content)
                    {
                        using var download = await client.Files.Download(file.FileID);
                        var bytes = await download.RawMessage.Content.ReadAsByteArrayAsync();
                        if (bytes.AsSpan().StartsWith(new byte[] {137, 80, 78, 71, 13, 10, 26, 10})) return bytes;
                    }
                }
                // Claude can pause a long-running tool. Resume it in the same container.
                if (reply.StopReason != BetaStopReason.PauseTurn) break;
                conversation.Add(new BetaAssistantMessageParam {
                    Content = reply.Content.Select(block => new BetaContentBlockParam(block.Json)).ToList()
                });
                container = reply.Container?.ID;
            }
            throw new InvalidOperationException("Claude did not return a PNG file.");
        }
        finally
        {
            if (sourceId is not null) await client.Files.Delete(sourceId);
        }
    }
}
