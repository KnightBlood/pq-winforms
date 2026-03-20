namespace progressquest
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                // Added: support a test command to load a legacy .pq file and print parsed output.
                var args = Environment.GetCommandLineArgs();
                if (args.Length >= 3 && args[1] == "--test-load")
                {
                    string path = args[2];
                    try
                    {
                        var c = SaveGameManager.LoadGame(path);
                        Console.WriteLine("Loaded character from: " + path);
                        var json = System.Text.Json.JsonSerializer.Serialize(c, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                        Console.WriteLine(json);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Test load failed: " + ex.Message);
                    }
                    return;
                }

                ApplicationConfiguration.Initialize();
                Application.Run(new FrontForm());
        }
    }
}