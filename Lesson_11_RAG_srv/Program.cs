using DotNetEnv;

Env.NoClobber().TraversePath().Load();

Console.WriteLine("RAG System");
Console.WriteLine("=============");


Console.Write("Enter PDF file name: ");
string fileName = Console.ReadLine()!;

string path = Path.GetFullPath(Path.Combine(
    AppContext.BaseDirectory,
    "..", "..", "..",
    "Data",
    fileName));

await GptPdf.Run(path);
// await GeminiPdf.Run(path);
// await ClaudePdf.Run(path);
