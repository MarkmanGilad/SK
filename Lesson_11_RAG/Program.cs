using DotNetEnv;

Env.NoClobber().TraversePath().Load();

Console.WriteLine("RAG System");
Console.WriteLine("=============");

Console.Write("Do you want to load and index a PDF? (Y/N): ");
var loadPdf = Console.ReadKey().KeyChar;
Console.WriteLine();

if (loadPdf == 'Y' || loadPdf == 'y')
{
    Console.Write("Do you want to delete existing namespace first? (Y/N): ");
    var deleteNameSpace = Console.ReadKey().KeyChar;
    Console.WriteLine();

    var pdfLoader = new PdfLoader();
    var pineconeClient = new PineconeClient();

    if (deleteNameSpace == 'Y' || deleteNameSpace == 'y')
    {
        await pineconeClient.ClearNameSpace();
        Console.WriteLine("NameSpace cleared");
    }

    Console.Write("Enter PDF file name: ");
    string fileName = Console.ReadLine()!;

    Console.WriteLine("Loading PDF...");

    var documents = pdfLoader.LoadParagraphs(fileName);
    Console.WriteLine($"Loaded {documents.Count} chunks");

    Console.WriteLine("Indexing documents...");
    await pineconeClient.AddDocuments(documents);
    Console.WriteLine("Documents indexed");
}

Console.WriteLine("\nRAG Chat Started!");
Console.WriteLine("Ask questions about your documents. Type 'quit' to exit.\n");

await GptRag.Run();
// await GeminiRag.Run();
// await ClaudeRag.Run();
