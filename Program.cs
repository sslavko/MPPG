namespace MPPG
{
    internal static class Program
    {
        static readonly object LogLock = new();

        static readonly string LogPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MPPG",
            "exit-trace.log");

        static void Log(string msg)
        {
            try
            {
                lock (LogLock)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
                    File.AppendAllText(LogPath, $"[{DateTime.Now:O}] {msg}{Environment.NewLine}");
                }
            }
            catch
            {
                // Never mask the original exit path if logging fails.
            }
        }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Log("--- App started ---");

            Application.ApplicationExit += (_, _) =>
                Log($"ApplicationExit:\n{Environment.StackTrace}");

            AppDomain.CurrentDomain.ProcessExit += (_, _) =>
                Log($"ProcessExit:\n{Environment.StackTrace}");

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var mainForm = new MainForm();
            mainForm.FormClosing += (_, e) =>
                Log($"FormClosing (CloseReason={e.CloseReason}):\n{Environment.StackTrace}");

            Application.Run(mainForm);
        }
    }
}