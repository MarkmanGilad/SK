const string question = "Why is the sky blue? Answer in one sentence.";

// Choose one call. Each example sends the same question.
// Use the SDK
Console.WriteLine(await OpenAI_SDK_Response.Call(question));
// Console.WriteLine(await Gemini_SDK.Call(question));
// Console.WriteLine(await Claude_SDK.Call(question));

// Send the same question over HTTP
// Console.WriteLine(await OpenAI_Http.Call(question));
// Console.WriteLine(await Gemini_Http.Call(question));
// Console.WriteLine(await Claude_Http.Call(question));
