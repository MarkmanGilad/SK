#pragma warning disable OPENAI001
using DotNetEnv;
using OpenAI.Responses;

public class GPT_Edit_Image
{
    public async Task Run()
    {
        Env.NoClobber().TraversePath().Load();
        
        var systemPrompt = """
            You may use the image generation tool to edit images.
            When the user asks to edit an image, use the provided image and the prompt to create the edited version.
            After editing an image, always return a short text explaining what you changed.
            """;

        var imageGenerationTool = ResponseTool.CreateImageGenerationTool(model: ModelSettings.Image);

        var openai = new OpenAI_Tools(
            model: ModelSettings.Gpt,
            systemPrompt: systemPrompt,
            tools: new List<ResponseTool> { imageGenerationTool });
        
        // Editing starts with the source image as well as the prompt.
        Console.WriteLine("Enter file to edit from folder Img/:(robot_tennis_2.png): ");
        var fileName = Console.ReadLine();
        var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Img", fileName));
        Console.WriteLine($"Image to edit: {filePath} \n");
        
        Console.Write("Edit prompt: ");
        var editPrompt = Console.ReadLine();
        var bytes = await File.ReadAllBytesAsync(filePath);
        var mime = Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".gif" => "image/gif",
            _ => throw new ArgumentException("Choose a PNG, JPEG, WebP or GIF image.")
        };
        var image = ResponseContentPart.CreateInputImagePart(BinaryData.FromBytes(bytes, mime));
        var text = ResponseContentPart.CreateInputTextPart(editPrompt);
        var message = ResponseItem.CreateUserMessageItem(new[] { text, image });
        var response = await openai.Call(new List<ResponseItem> { message });
        Console.WriteLine($"\n{response.GetOutputText()}\n");
    }
}