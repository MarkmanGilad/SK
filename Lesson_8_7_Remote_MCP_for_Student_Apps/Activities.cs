internal class McpActivity
{
    public string ServerUrl { get; init; } = "";
    public string Tool { get; init; } = "";
    public string Question { get; init; } = "";
}

internal static class Activities
{
    public static McpActivity VideoQuiz = new()
    {
        ServerUrl = "https://cleantranscript.com/mcp",
        Tool = "get_youtube_transcript",
        Question = "Read the captions of https://www.youtube.com/watch?v=2tM1LFFxeKg with timestamps. Make a three-question quiz in Hebrew. Give each answer and its timestamp."
    };

    public static McpActivity TournamentDiagram = new()
    {
        ServerUrl = "https://flowsimp.com/mcp",
        Tool = "create_flowchart",
        Question = "Draw a knockout bracket for four school teams: Owls, Foxes, Bees and Lions. Include two semifinals and a final. Print the shareUrl and editUrl exactly as returned by the tool."
    };

    public static McpActivity VideoForSchoolFilm = new()
    {
        ServerUrl = "https://videograb.openkrill.app/mcp",
        Tool = "search_free_videos",
        Question = "Find two ocean-wave clips for a school film. Give the source page, creator, license and credit line for each result. Answer in Hebrew."
    };

    public static McpActivity ClubInvitation = new()
    {
        ServerUrl = "https://www.hebcal.com/mcp",
        Tool = "convert-hebrew-to-gregorian",
        Question = "Use Hebcal to convert 15 Shevat 5787 to a Gregorian date. Return only the date from the tool in yyyy-MM-dd format."
    };

    public static McpActivity OpenAiDocs = new()
    {
        ServerUrl = "https://developers.openai.com/mcp",
        Tool = "search_openai_docs",
        Question = "How do I stream a Responses API answer in C#? Include the documentation link."
    };
}
