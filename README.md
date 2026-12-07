# AI Programming in C#

## Install and run

1. Check out `Hishtalmot2027` and open [SK.sln](SK.sln) in Visual Studio 2026 with the .NET 10 SDK.
2. The default token example runs locally. Before the first API call, copy [.env_example](.env_example) to `.env` beside the solution or use your existing file. Set the key for the provider you want to run: `OPENAI_API_KEY` for GPT, `GOOGLE_API_KEY` for Gemini or `ANTHROPIC_API_KEY` for Claude.
3. Set **Lesson_1_1_Tokens** as the startup project. Open its `Program.cs`, leave one example call active and comment out the others with `//`. Press **F5**. Repeat the same steps for each lesson in order. Each project contains its own version of the C# classes at that point in the tutorial. To run a single project on its own, open its `.csproj` and place your `.env` beside it or in a parent folder.

## Lesson 1.1 · See how text becomes tokens

Language models process tokens, which can represent a word, part of a word or punctuation. Run the sample sentence, then change `text` in `Program.cs` to try a sentence of your own. The OpenAI tokenizer runs locally and prints each piece, its numeric ID and the total count. Run the same text through the Gemini and Claude counters to compare totals. Their services require the selected provider’s key, and Claude’s count includes message formatting. [Token example](Lesson_1_1_Tokens/Program.cs)

## Lesson 1.2 · Make your first API request

Set **Lesson_1_2_First_API** as the startup project. Run the question “Why is the sky blue?” or change `question` in `Program.cs` before pressing F5. In the SDK version, follow the three steps in each provider’s file: create the client, send the question and read the answer. [Run the example](Lesson_1_intro/Program.cs) · [GPT SDK](Lesson_1_intro/OpenAI_SDK_Response.cs) · [Gemini SDK](Lesson_1_intro/Gemini_SDK.cs) · [Claude SDK](Lesson_1_intro/Claude_SDK.cs)

Switch to one of the HTTP lines in the same `Program.cs` to send the same question directly with `HttpClient`. Compare the authentication header, JSON request and text returned by each provider. GPT uses Responses, Gemini uses GenerateContent and Claude uses Messages. [GPT HTTP](Lesson_1_intro/OpenAI_Http.cs) · [Gemini HTTP](Lesson_1_intro/Gemini_Http.cs) · [Claude HTTP](Lesson_1_intro/Claude_Http.cs)

## Lesson 2 · Send independent requests

Tell the model your name, then ask “What is my name?” The program sends only the latest message on each turn, so the second request contains no record of your introduction. To repeat the experiment with another model, switch the active line in `Program.cs`. [Lesson 2 code](Lesson_2_StateLess/Program.cs)

```csharp
await GptExample.Run();
// await GeminiExample.Run();
// await ClaudeExample.Run();
```

## Lesson 3 · Give the conversation a history

Repeat the name experiment. This time the application keeps the user’s messages and the model’s replies and includes them in the next request. A second example lets the provider store the conversation and sends the previous response, interaction or message ID with the next question. [Lesson 3 code](Lesson_3_History/Program.cs) · [GPT before history](Lesson_2_StateLess/OpenAI_SDK_Response.cs) · [GPT with history](Lesson_3_History/OpenAI_SDK_Response.cs)

## Lesson 4 · Set the assistant’s instructions

Enter a system prompt such as “Answer in one sentence,” then ask two different questions. The program applies the same instruction throughout the conversation. Change the instruction and rerun the example to see how it affects the replies. [Lesson 4 code](Lesson_4_Prompts/Program.cs)

## Lesson 5 · Configure a model request

Keep the question fixed and change a setting in the selected provider’s file. GPT demonstrates a limit on output tokens and a reasoning setting, Claude sets an output limit, and Gemini configures sampling and a stop sequence. Each example shows where those options enter the C# request. [Lesson 5 code](Lesson_5_settings/Program.cs)

## Lesson 6 · Display a streaming answer

Ask for a long answer and watch the console display it as it arrives. The C# program reads updates with `await foreach`, prints each piece of text and keeps the completed reply for the conversation. [Lesson 6 code](Lesson_6_streaming/Program.cs)

## Lesson 7.1 · Read and write JSON in C#

Run the project offline. Serialize one student and a list of students, then read `student.json` and `list.json` back into C# objects. Open `countries.json` to see an array inside an object. Compare its fields with the schema, then change a population and run again to see the number printed from `Country.Population`. [JSON example](Lesson_7_1_JSON/JSON_example.cs) · [Sample data](Lesson_7_1_JSON/countries.json) · [JSON Schema](Lesson_7_1_JSON/countries.schema.json)

## Lesson 7.2 · Structured output from a model API

Choose GPT, Gemini or Claude in `Program.cs`. The program asks the same population question three ways: as plain text, with a request for a JSON array in the prompt, and with a JSON Schema attached to the API request. In the last call, the model supplies the JSON that came from a local file in 7.1. The same `CountriesResponse` and `Country` classes let C# read and print each population. [Choose a provider](Lesson_7_2_Structured_Output/Program.cs) · [GPT](Lesson_7_2_Structured_Output/OpenAI_example.cs) · [Gemini](Lesson_7_2_Structured_Output/Gemini_example.cs) · [Claude](Lesson_7_2_Structured_Output/Claude_example.cs)

## Lesson 8 · Give an agent tools

Open **Lesson 8 - Agent tools** in Solution Explorer. Each project is a separate console example.

### 8.1 · Local C# functions: date and time

Ask for the current time. The model requests a tool, the application runs its own clock method and the result goes back to the model for the answer. The same project includes one-action and multiple-action JSON examples so you can follow the steps before using native function calling. [Date and time](Lesson_8_1_Date_and_Time_Functions/Program.cs)

### 8.2 · Add web search with Tavily

The agent keeps its date and time methods and gains a web search method. The C# method calls Tavily with `TAVILY_API_KEY` and returns the search results through the same tool-calling flow. [Web search](Lesson_8_2_Web_Search_with_Tavily/Program.cs)

### 8.3 · Query the course database

Ask a question about the course database. The agent can inspect the schema and request a SQL operation, while C# runs the operation against SQL Server LocalDB. The SQL tool looks for `AI_Programming.mdf` beside the project or in the solution folder. A standalone copy needs the database files and the LocalDB instance configured in the tool. [Database example](Lesson_8_3_SQL_Database_Tools/Program.cs) · [SQL tool](Lesson_8_3_SQL_Database_Tools/SQLTools.cs)

### 8.4 · Use provider-hosted web search

Enable the selected provider’s built-in web search and ask about a recent event. The model provider runs the search and returns the answer in the same request. [Hosted search](Lesson_8_4_Provider_Hosted_Web_Search/Program.cs)

### 8.5 · Save a Python chart

The model runs Python on its provider’s server to plot four months of reading data. C# saves the resulting PNG in `Plots` and prints its path. The GPT example shows how to follow the file reference returned by Code Interpreter and download it with the SDK. [Python chart](Lesson_8_5_Python_Charts/Program.cs) · [GPT download](Lesson_8_5_Python_Charts/GptPlot.cs)

### 8.6 · Combine local and hosted tools

Give the agent access to local methods and hosted capabilities in one conversation. Follow which tool it requests for a database question or a calculation and how the returned information contributes to its answer. [Combined tools](Lesson_8_6_Combine_Local_and_Hosted_Tools/Program.cs)

### 8.7 · Use existing MCP servers in a student app

Set **Lesson_8_7_Remote_MCP_for_Student_Apps** as the startup project. Select one activity and one model in `Program.cs`, then press F5 and Enter. The model provider calls the selected MCP server and returns the result in the same request. Each student activity uses an existing server with free access for the demonstrated use. Model API usage is billed separately.

- **YouTube quiz.** Turn the captions of a TED-Ed sports science video into three questions, with a timestamp for checking each answer. The video must have available captions. [CleanTranscript · free tier](https://cleantranscript.com/mcp)
- **School film.** Find two ocean-wave clips, then compare their source links, licenses and credit lines before choosing a clip. [Video Grab](https://tools.openkrill.app/tools/videograb)
- **Tournament bracket.** Turn four team names into a diagram. Open the view link to see the bracket or the edit link to change a team. [FlowSimp](https://github.com/flowsimp/flowsimp-mcp)
- **Calendar and email.** Ask Hebcal for the date of Tu BiShvat. Enable `ClubFiles.Save(answer)` to turn that date into an all-day calendar file and a draft email on your computer. [Hebcal MCP](https://www.hebcal.com/home/5027/jewish-calendar-model-context-protocol-mcp) · [Calendar and email code](Lesson_8_7_Remote_MCP_for_Student_Apps/ClubFiles.cs)

[Start the MCP project](Lesson_8_7_Remote_MCP_for_Student_Apps/Program.cs) · [Activity questions and tool names](Lesson_8_7_Remote_MCP_for_Student_Apps/Activities.cs) · [Hebrew instructions](Lesson_8_7_Remote_MCP_for_Student_Apps/README.md)

## Lesson 9 · Work with images and speech

Start with an image prompt. Each version saves the image in `Images` and prints its location. The Gemini example uses the file extension that matches the returned image format. In the GPT example the Responses image tool returns the image bytes directly via `ImageResultBytes`. The editing example also takes an existing image as input. [Save an image](Lesson_9_Simple_Image/Program.cs) · [GPT image request and file save](Lesson_9_Simple_Image/GptImage.cs) · [Create or edit](Lesson_9_images_Voice_2/Program.cs)

The speech example turns text into a WAV file with Gemini text-to-speech. Selecting GPT or Claude for narration adds a step in which that model prepares the text, so those versions need its key as well as the Google key. [Images and speech](Lesson_9_images_Voice/Program.cs)

## Lesson 10 · Compare meanings with embeddings

An embedding represents a passage as a vector of numbers. OpenAI creates the vectors, then C# calculates cosine similarity for pairs of sentences. Compare the scores for a queen, a king and an apple pie, then run the longer examples to see how rewording a passage affects its score. This lesson needs only the OpenAI key. [Lesson 10 code](Lesson_10_Embedding/Program.cs)

## Lesson 11 · Answer questions from documents

The first project splits a PDF into passages, creates their embeddings with OpenAI and stores them in Pinecone. Ask a question and the agent can call the same search tool to retrieve relevant passages before answering. GPT, Gemini and Claude all use the same index and OpenAI embedding model. This example needs the OpenAI and Pinecone keys, access to the configured index and the selected agent’s key. [Pinecone example](Lesson_11_RAG/Program.cs) · [Index settings](Lesson_11_RAG/PineconeClient.cs)

The second project lets you ask follow-up questions about a PDF in its `Data` folder. GPT uploads and indexes the document with hosted File Search. Gemini and Claude send the document as a PDF attachment and answer from its contents. [PDF example](Lesson_11_RAG_srv/Program.cs)

## Lesson 12 · Connect the examples to a user interface

The Razor Pages example connects chat, PDF summarization, document search, image generation and speech to page handlers. Open a handler to see where a browser action reaches the C# code. The document search page uses a local Chroma service and OpenAI embeddings. Running this project requires the **ASP.NET and web development** workload. [Razor project](Lesson_12_Razor_Pages/Program.cs) · [Page handlers](Lesson_12_Razor_Pages/Pages)

## Windows Forms examples

The desktop examples connect a Send button to an asynchronous C# chat call. The first two forms show sending a message and clearing the history. The third adds a system prompt and streams the reply. The last two show how to disable input while waiting and display the reply or an error. Install **.NET desktop development** and choose the provider in the form project’s `Program.cs`. [Form 1](WinForm_1/Program.cs) · [Form 2](WinForm_2/Program.cs) · [Form 3](WinForm_3/Program.cs) · [Form 4](WinForm_4/Program.cs) · [Form 5](WinForm_5/Program.cs)

Course materials by Gilad Markman. [Author's site](https://webprogramming.azurewebsites.net/) · [Course slides](https://www.dropbox.com/scl/fo/upt25ke47aqeprnccitla/AEdxFqKDXbm_cGPXEY_w8h4?rlkey=v58m7u94svuz3owii4xjigft4&dl=0) · [Video playlist](https://www.youtube.com/playlist?list=PLDDjraqDVBZYs5J5PCp_KSXCeP29JzYuM)
