// Choose one activity.
var activity = Activities.VideoQuiz;
// var activity = Activities.TournamentDiagram;
// var activity = Activities.VideoForSchoolFilm;
// var activity = Activities.ClubInvitation;
// var activity = Activities.OpenAiDocs;

Console.WriteLine(activity.Question);
Console.WriteLine("Press Enter to run this question, or type your own:");
string? input = Console.ReadLine();
string question = string.IsNullOrWhiteSpace(input) ? activity.Question : input;

var server = new Uri(activity.ServerUrl);

// Choose one model. Its provider calls the remote MCP server.
string answer = await GptMcp.Ask(server, activity.Tool, question);
// string answer = await GeminiMcp.Ask(server, activity.Tool, question);
// string answer = await ClaudeMcp.Ask(server, activity.Tool, question);
Console.WriteLine(answer);

// For ClubInvitation, uncomment this line to save the date and a draft invitation.
// ClubFiles.Save(answer);
