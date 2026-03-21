using System;
using System.Windows.Forms;
using progressquest.Core;

namespace progressquest.Forms
{
    /// <summary>
    /// 服务器选择窗体
    /// 移植自 Delphi SelServ.pas
    /// </summary>
    public partial class ServerSelectForm : Form
    {
        private string selectedServer = "";
        private string selectedHost = "";
        
        public ServerSelectForm()
        {
            InitializeComponent();
        }
        
        public string SelectedServer => selectedServer;
        public string SelectedHost => selectedHost;

        #region Event Handlers

        private void Timer1Timer(object sender, EventArgs e)
        {
            Timer1.Enabled = false;
            Fetch("");
        }

        private void ServersClick(object sender, EventArgs e)
        {
            if (Servers.SelectedIndex >= 0 && Servers.Items.Count > 0)
            {
                var item = Servers.Items[Servers.SelectedIndex];
                if (item is ServerEntry server)
                {
                    Desc.Text = server.Description;
                    SelectButton.Enabled = true;
                }
            }
        }

        private void ServersDblClick(object sender, EventArgs e)
        {
            if (SelectButton.Enabled)
                SelectClick(sender, e);
        }

        private void AccessCodeChange(object sender, EventArgs e)
        {
            // TODO: Implement access code validation
        }

        private void SelectClick(object sender, EventArgs e)
        {
            if (Servers.SelectedIndex >= 0 && Servers.Items.Count > 0)
            {
                var item = Servers.Items[Servers.SelectedIndex];
                if (item is ServerEntry server)
                {
                    selectedServer = server.Name;
                    selectedHost = server.Host;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        #endregion

        #region Public Methods

        public bool Go()
        {
            Timer1.Enabled = true;
            return ShowDialog() == DialogResult.OK;
        }

        #endregion

        #region Private Methods

        private void Fetch(string path)
        {
            SelectButton.Enabled = false;
            Servers.Items.Clear();
            Text = "Progress Quest - Select Realm";
            if (!string.IsNullOrEmpty(path))
                Text += " [" + path + "]";
            Desc.Text = "Fetching realm list from server...";

            try
            {
                Cursor = Cursors.WaitCursor;
                try
                {
                    string url = "http://www.progressquest.com/list.php?rev=8&p=" + path;
                    if (AccessCode.Visible)
                        url += "&ac=" + Utilities.UrlEncode(AccessCode.Text);
                    
                    string reply = WebClient.DownloadString(url);
                    ParseServerList(reply);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error connecting to Progress Quest server: " + ex.Message);
                    DialogResult = DialogResult.Cancel;
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ParseServerList(string body)
        {
            // Format: ok|default|name1|opts1|host1|desc1|name2|opts2|host2|desc2|...
            var parts = body.Split('|');
            if (parts.Length < 2 || parts[0] != "ok")
            {
                MessageBox.Show("Invalid server list format.");
                return;
            }
            
            // 添加默认服务器
            Servers.Items.Add(new ServerEntry 
            { 
                Name = "Official Server", 
                Host = "http://www.progressquest.com", 
                Description = "The official Progress Quest server" 
            });
            
            // 解析其他服务器
            for (int i = 2; i + 3 < parts.Length; i += 4)
            {
                string name = parts[i];
                string opts = parts[i + 1];
                string host = parts[i + 2];
                string desc = parts[i + 3];
                
                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(host))
                {
                    Servers.Items.Add(new ServerEntry
                    {
                        Name = name,
                        Host = host,
                        Description = string.IsNullOrEmpty(desc) ? "No description available" : desc
                    });
                }
            }
            
            if (Servers.Items.Count > 0)
            {
                Servers.SelectedIndex = 0;
            }
        }

        private int CurrentOpts()
        {
            // TODO: Get current server options
            return 0;
        }

        #endregion
    }
}
