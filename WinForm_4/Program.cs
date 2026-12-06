using CourseAI;
using DotNetEnv;

namespace WinForm_4
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Env.NoClobber().TraversePath().Load();

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1(new GptProvider()));
            // Application.Run(new Form1(new GeminiProvider()));
            // Application.Run(new Form1(new ClaudeProvider()));
        }
    }
}
