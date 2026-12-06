# AI Programming in C# · Hishtalmot2027

These console projects show how to add an agent to a C# application. First, the program sends a question to GPT, Claude or Gemini. Later, the agent can call a C# method in the application, search documentation through a remote MCP server, or return a file that the application saves. The same C# calls can be used in a student's server project.

Course materials by Gilad Markman. [Author's site](https://webprogramming.azurewebsites.net/) · [Course slides](https://www.dropbox.com/scl/fo/upt25ke47aqeprnccitla/AEdxFqKDXbm_cGPXEY_w8h4?rlkey=v58m7u94svuz3owii4xjigft4&dl=0) · [Video playlist](https://www.youtube.com/playlist?list=PLDDjraqDVBZYs5J5PCp_KSXCeP29JzYuM)

## Run your first example in Visual Studio

1. Open the `Hishtalmot2027` branch and load [SK.sln](SK.sln) in **Visual Studio 2026** with the **.NET 10 SDK**. The Windows Forms examples use the **.NET desktop development** workload. The optional Razor Pages project also uses **ASP.NET and web development**.
2. If you already have a `.env` file beside the solution, use it. For a fresh checkout, copy [.env_example](.env_example) to `.env` in the same folder. Set the key for the model you intend to run.
3. In **Solution Explorer**, right-click **Lesson_1_intro** and select **Set as Startup Project**. Beside the green Run button, choose **GPT**, **Claude** or **Gemini**. Press **F5** and enter a question in the console.
4. To see the model use a tool, set **Lesson_8_MCP** as the startup project, choose **GPT** or **Claude**, and press **F5**. Press **Enter** at the prompt to run the built-in question about streaming Responses in C#. The console prints the name of the tool when the model calls it, followed by the answer.

| Provider | Key in `.env` | API used by the C# examples |
|---|---|---|
| OpenAI | `OPENAI_API_KEY` | GPT uses the Responses API for conversation and tools. The vector examples use the dedicated embeddings client. |
| Anthropic | `ANTHROPIC_API_KEY` | Claude uses the Messages API. The basic chat examples use the official SDK's `AsIChatClient` adapter. |
| Google | `GOOGLE_API_KEY` | Gemini uses the Google Gen AI SDK's `GenerateContentAsync` for chat, tools and media. |

The default text models are `gpt-5.4-mini`, `claude-sonnet-5-5` and `gemini-3.8-flash`. To change them, set `OPENAI_MODEL`, `ANTHROPIC_MODEL` or `GEMINI_MODEL` in `.env`. The GPT image tool has its own `OPENAI_IMAGE_MODEL` setting. [Model and key settings](CourseAI/CourseModels.cs)

## Three examples worth opening first

| To see how to… | Start here | What to look for |
|---|---|---|
| Let an agent call your own C# code | [GPT date and time example](Lesson_8_Tools/Tools3_GPT.cs) | The model requests `GetDate` or `GetTime`. The application runs the method and sends back its result with the call ID. |
| Give an agent a tool that already exists | [MCP console program](Lesson_8_MCP/Program.cs) · [GPT request](Lesson_8_MCP/GptMcp.cs) · [Claude request](Lesson_8_MCP/ClaudeMcp.cs) | Both requests give the model access to `search_openai_docs` on the public OpenAI Docs MCP server. The model provider handles the exchange with the server. Only the selected model's key is needed. The MCP server is free to access. Model usage follows the provider's pricing. |
| Save an artifact from the model | [Create an image](Lesson_9_Simple_Image/CreateImage.cs) · [Draw a Python chart](Lesson_8_Python_Plot/SavePythonPlot.cs) | Both projects save a PNG and print its path. The image example writes bytes to `Images`. The chart example plots four months of reading data and writes to `Plots`. Python runs on the provider's server. |

For GPT image generation, the SDK exposes the PNG bytes on the typed image result as `ImageResultBytes`. A chart produced by Code Interpreter follows a different path. The response contains a file reference, and `DownloadContainerFileAsync` downloads the bytes. For Claude, the hosted code tool draws or edits the PNG with Python, and the Anthropic Files API downloads it. [GPT media helper](CourseAI/ResponsesMedia.cs) · [Claude file helper](CourseAI/ClaudeFiles.cs)

## Lesson guide

### Model basics

| Project | What the example does |
|---|---|
| [1 · Introduction](Lesson_1_intro/Program.cs) | Sends one question through the selected SDK. Use `--http` to see the underlying HTTP request. Use `--tokens` for the local tokenizer demonstration, or `--claude --tokens` to count input tokens with Claude. |
| [2 · Stateless calls](Lesson_2_StateLess/Program.cs) | Sends only the latest question. Give the model a name, then ask for it in the next turn. |
| [3 · History](Lesson_3_History/Program.cs) | Repeats the same conversation while keeping earlier turns. The GPT variant `--server-history` continues the conversation with the previous response ID. |
| [4 · System prompts](Lesson_4_Prompts/Program.cs) | Reads an instruction once and applies it throughout the conversation. Try “Answer in one sentence” with each of the three providers. |
| [5 · Model settings](Lesson_5_settings/Program.cs) | GPT sets an output limit and reasoning effort. Claude sets an output limit of 512 tokens. Gemini demonstrates sampling settings and a stop sequence. |
| [6 · Streaming](Lesson_6_streaming/Program.cs) | Uses `await foreach` to print text as it arrives. Compare the three providers' streaming code in the same project. |
| [7 · Structured output](Lesson_7_JSON/Program.cs) | Requests a list of countries and populations as text, then as JSON requested in the prompt, then with a schema. The examples parse the structured answer into C# objects. |

### Agents and tools

| Project | What the application runs |
|---|---|
| [8 · Date and time tools](Lesson_8_Tools/Program.cs) | The default example exposes real C# functions. The earlier `--one-step` and `--multi-step` examples show how a model can select an action using structured JSON. |
| [8 · Web search from C#](Lesson_8_Tools2/Program.cs) | The model can request a Tavily search. The application calls Tavily with `TAVILY_API_KEY` and returns the results to the model. |
| [8 · Database tools](Lesson_8_Tools3/Program.cs) | The model can inspect the schema and request SQL operations against the course database. The example uses `AI_Programming.mdf` and the SQL Server LocalDB instance named in [SQLTools.cs](Lesson_8_Tools3/SQLTools.cs). |
| [8 · Provider-hosted web search](Lesson_8_Tools4/Program.cs) | GPT, Claude and Gemini each use their provider's hosted web search tool. |
| [8 · Remote MCP](Lesson_8_MCP/Program.cs) | GPT and Claude search the same OpenAI documentation server. The application sends one model request. The project includes separate Visual Studio launch profiles for the two providers. |
| [8 · Combined tools](Lesson_8_Tools5/Program.cs) | Combines local tools with hosted search and artifact generation. The trace shows tool calls, results and available execution output. |

In the explicit GPT and Gemini loops, one model response may request several C# functions. The application collects the results, returns them together, and finishes when there are no local calls left. After five tool rounds it asks for the final answer with further calls disabled. In the Claude date and time example, the SDK invokes the registered C# functions. [GPT loop](Lesson_8_Tools/Tools3_GPT.cs) · [Gemini loop](Lesson_8_Tools/Tools3_Gemini.cs) · [Claude tools](Lesson_8_Tools/ClaudeTools.cs)

GPT keeps the response items in the conversation history and matches each result to its call ID. Gemini keeps the full model turn and returns the function name and ID with the result. For the provider-specific details, see [OpenAI function calling](https://developers.openai.com/api/docs/guides/function-calling), [Google's guide to migrating from GenerateContent to Interactions](https://ai.google.dev/gemini-api/docs/migrate-to-interactions), and the [Anthropic C# SDK guide](https://platform.claude.com/docs/en/api/sdks/csharp).

### Images, voice and documents

| Project | What it produces or retrieves |
|---|---|
| [9 · Images and voice](Lesson_9_images_Voice/Program.cs) | The default voice path reads text aloud with Gemini TTS and saves a WAV file. Selecting Claude adds a narration preparation step and requires both Anthropic and Google keys. Use `--image` for image generation. |
| [9 · Create or edit an image](Lesson_9_images_Voice_2/Program.cs) | The default action edits a source image in the project's `Img` folder. Use `--create` for a new image. GPT and Gemini use image generation tools or models. Claude uses hosted Python to edit or draw the image. |
| [10 · Embeddings](Lesson_10_Embedding/Program.cs) | Creates OpenAI embeddings for sentences and calculates cosine similarity in C#. Selecting Claude adds an explanation of those scores and still requires the OpenAI embedding key. |
| [11 · Search a Pinecone index](Lesson_11_RAG/Program.cs) | Optionally splits a PDF into chunks and indexes them using OpenAI embeddings. GPT or Claude can then search the chunks to answer questions. This example needs `PINECONE_API_KEY` and access to the index configured in [PineconeClient.cs](Lesson_11_RAG/PineconeClient.cs). |
| [11 · Ask questions about a PDF](Lesson_11_RAG_srv/Program.cs) | Choose a PDF from the project's `Data` folder. GPT uploads it, waits for indexing, and uses hosted File Search. Claude attaches the PDF to the conversation. Each path uses only its own model key. |

### User interfaces

The [Razor Pages project](Lesson_12_Razor_Pages) includes chat, PDF summarization, document search, images and voice. Its chat and summarization pages use GPT Responses or Claude Messages. Set `COURSE_PROVIDER=claude` in `.env` to select Claude. The document search page uses a local Chroma service and OpenAI embeddings.

The Windows Forms examples reuse the same chat clients. [WinForm_1](WinForm_1/Form1.cs) uses GPT or Claude. [WinForm_2](WinForm_2/Form1.cs), [WinForm_4](WinForm_4/Form1.cs) and [WinForm_5](WinForm_5/Form1.cs) use Gemini or Claude. [WinForm_3](WinForm_3/Form1.cs) has a provider selector and streams the answer from GPT, Claude or Gemini.
