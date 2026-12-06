using CourseAI;

internal static class GptPdf
{
    public static async Task Run(string path)
    {
        Console.WriteLine("Uploading PDF...");

        var openAI = new OpenAI_Tools(CourseAI.CourseModels.Gpt);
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
    }
}
