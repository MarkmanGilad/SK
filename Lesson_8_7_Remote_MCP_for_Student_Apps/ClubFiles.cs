using System.Globalization;

internal static class ClubFiles
{
    public static void Save(string answer)
    {
        // Use the date from the MCP tool only if it is a complete ISO date.
        if (!DateOnly.TryParseExact(answer.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
        {
            Console.WriteLine("Expected a date in yyyy-MM-dd format. No files were created.");
            return;
        }

        string id = Guid.NewGuid().ToString("N");
        string folder = Directory.CreateDirectory(Path.Combine("Invitations", id)).FullName;
        string start = date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        string end = date.AddDays(1).ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        string stamp = DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);

        // An all-day calendar event ends at the start of the next day.
        string calendar = string.Join("\r\n", "BEGIN:VCALENDAR", "VERSION:2.0",
            "PRODID:-//School Club//Invitations//EN", "BEGIN:VEVENT", $"UID:{id}@school.example",
            $"DTSTAMP:{stamp}", $"DTSTART;VALUE=DATE:{start}", $"DTEND;VALUE=DATE:{end}",
            "SUMMARY:School garden club - Tu BiShvat", "END:VEVENT", "END:VCALENDAR", "");
        File.WriteAllText(Path.Combine(folder, "club.ics"), calendar);

        // Open the draft in a mail app and choose recipients yourself.
        string draft = string.Join("\r\n", "X-Unsent: 1", "Subject: School garden club invitation",
            "MIME-Version: 1.0", "Content-Type: text/plain; charset=utf-8", "",
            $"Join us for Tu BiShvat on {date:yyyy-MM-dd}. Bring your garden notebook!", "");
        File.WriteAllText(Path.Combine(folder, "invitation.eml"), draft);
        Console.WriteLine($"Calendar event and email draft saved in {folder}");
    }
}
