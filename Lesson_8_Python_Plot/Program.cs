public static class PlotLesson
{
    public static async Task Main(string[] args)
    {
        const string prompt = "Use Python and matplotlib to draw a bar chart of books read by a class: January 12, February 18, March 15, April 24. Label the axes.";

        await GptPlot.Save(prompt);
        // await GeminiPlot.Save(prompt);
        // await ClaudePlot.Save(prompt);
    }
}
