using DotNetEnv;

Env.NoClobber().TraversePath().Load();

Console.WriteLine("RAG System");
Console.WriteLine("=============");

OpenAI_Tools openAI;

Console.Write("Enter PDF file name: ");
string fileName = Console.ReadLine()!;

string path = Path.GetFullPath(Path.Combine(
    AppContext.BaseDirectory,
    "..", "..", "..",
    "Data",
    fileName));

if (CourseAI.CourseModels.UseClaude)
{
    byte[] pdf = await File.ReadAllBytesAsync(path);
    var claude = new CourseAI.ClaudeChat("Answer only from the supplied PDF. Cite the page or say when the answer is missing.");
    var document = new Microsoft.Extensions.AI.DataContent(pdf, "application/pdf");
    bool first = true;
    while (true)
    {
        Console.Write("Question (blank or quit to exit): ");
        var question = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(question) || question.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;
        var message = new Microsoft.Extensions.AI.ChatMessage(Microsoft.Extensions.AI.ChatRole.User, question);
        if (first) message.Contents.Insert(0, document);
        Console.WriteLine(await claude.Call(message));
        first = false;
    }
    return;
}

Console.WriteLine("Uploading PDF...");

openAI = new OpenAI_Tools(CourseAI.CourseModels.Gpt);
string fileId = await openAI.UploadFile(path);
string? vectorStoreId = null;
try
{
    vectorStoreId = await openAI.CreateVectorStore(fileId);

    await openAI.WaitForIndex(vectorStoreId, fileId);
    Console.WriteLine("PDF indexed");

    Console.WriteLine("\nRAG Chat Started!");
    Console.WriteLine("Ask questions about your documents. Type 'quit' to exit.\n");

    var ragChat = new RagChat(vectorStoreId);

    while (true)
    {
        Console.Write("You: ");
        var question = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(question) || question.ToLower() == "quit")
            break;

        var answer = await ragChat.GetAnswer(question);
        Console.WriteLine($"AI: {answer}\n");
    }
}
finally
{
    if (vectorStoreId != null) await openAI.DeleteVectorStore(vectorStoreId);
    await openAI.DeleteUploadedFile(fileId);
}
