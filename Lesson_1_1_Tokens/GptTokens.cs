using Microsoft.ML.Tokenizers;

internal static class GptTokens
{
    public static void Run(string text)
    {
        var tokenizer = TiktokenTokenizer.CreateForEncoding("o200k_base");
        var tokens = tokenizer.EncodeToTokens(text, out _);
        Console.WriteLine($"Input tokens: {tokens.Count}");
        foreach (var token in tokens)
            Console.WriteLine($"{token.Id}  {token.Value}");
    }
}
