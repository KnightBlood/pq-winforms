using System;
using System.Windows.Forms;
using progressquest.Forms;

namespace progressquest
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // Show front form
            using (var frontForm = new FrontForm())
            {
                DialogResult result = frontForm.ShowDialog();
                
                if (result == DialogResult.OK)
                {
                    // New Character
                    StartNewCharacter();
                }
                else if (result == DialogResult.Retry)
                {
                    // Load Game - file already selected in OpenDialog
                    string saveFile = frontForm.OpenDialog1.FileName;
                    StartGameWithSave(saveFile);
                }
                else if (result == DialogResult.Yes)
                {
                    // Select Realm
                    using (var serverSelectForm = new ServerSelectForm())
                    {
                        if (serverSelectForm.Go())
                        {
                            // Start game with selected server
                            StartGameWithServer(serverSelectForm.SelectedServer, serverSelectForm.SelectedHost);
                        }
                    }
                }
                // Cancel: Exit application - do nothing, just let it close
            }
        }

        private static void StartNewCharacter()
        {
            using (var newCharForm = new NewCharacterForm())
            {
                if (newCharForm.Go())
                {
                    // Character created, start game with character data
                    StartGame(newCharForm);
                }
            }
        }

        private static void StartGameWithSave(string saveFile)
        {
            using (var mainForm = new MainForm())
            {
                mainForm.LoadGame(saveFile);
                Application.Run(mainForm);
            }
        }

        private static void StartGameWithServer(string serverName, string serverHost)
        {
            // TODO: Implement online game with server synchronization
            // For now, start offline game
            using (var newCharForm = new NewCharacterForm())
            {
                if (newCharForm.Go())
                {
                    StartGame(newCharForm);
                }
            }
        }

        private static void StartGame(NewCharacterForm newCharForm)
        {
            using (var mainForm = new MainForm())
            {
                // 传递角色数据到 GameState
                mainForm.SetCharacterData(newCharForm);
                Application.Run(mainForm);
            }
        }
    }
}