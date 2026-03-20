using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace progressquest
{
    /// <summary>
    /// 服务器选择窗体 - 对应 Delphi 的 TServerSelectForm
    /// 用于选择游戏服务器（Realm）
    /// </summary>
    public partial class ServerSelectForm : Form
    {
        private MainForm mainForm;
        private List<string> serverNames = new List<string>();
        private List<string> serverHosts = new List<string>();
        private List<string> serverDescs = new List<string>();
        private List<int> serverOptions = new List<int>();
        private int defaultServerIndex = 0;

        public ServerSelectForm(MainForm owner)
        {
            InitializeComponent();
            mainForm = owner;

            // 绑定事件
            Servers.SelectedIndexChanged += Servers_SelectedIndexChanged;
            Servers.DoubleClick += Servers_DoubleClick;
            Select.Click += Select_Click;
            Button2.Click += Button2_Click;
            AccessCode.TextChanged += AccessCode_TextChanged;
            Timer1.Tick += Timer1_Tick;
        }

        /// <summary>
        /// 打开窗口并返回结果
        /// </summary>
        public bool Go()
        {
            Timer1.Enabled = true;
            return ShowDialog() == DialogResult.OK;
        }

        private void Timer1_Tick(object? sender, EventArgs e)
        {
            Timer1.Enabled = false;
            Fetch("");
        }

        private void Servers_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (Servers.SelectedIndex >= 0 && Servers.SelectedIndex < serverDescs.Count)
            {
                Desc.Text = serverDescs[Servers.SelectedIndex];
                AccessCode.Visible = (CurrentOpts() & 8) > 0;
                AccessCode_TextChanged(sender, e);
            }
        }

        private void Servers_DoubleClick(object? sender, EventArgs e)
        {
            if (Select.Enabled)
                Select_Click(sender, e);
        }

        private void Select_Click(object? sender, EventArgs e)
        {
            int opts = CurrentOpts();
            
            // 选项含义:
            // 1: account required to create char
            // 2: password required to create char
            // 4: is a dir (需要获取子服务器)
            // 8: password required to select
            // 16: use progressquest.com for creates!
            // 32: disable it!

            if ((opts & 4) > 0)
            {
                // 这是一个目录，需要获取子服务器
                Fetch(serverHosts[Servers.SelectedIndex]);
            }
            else
            {
                // 选择此服务器
                mainForm.SetHostAddr(serverHosts[Servers.SelectedIndex]);
                mainForm.SetHostName(serverNames[Servers.SelectedIndex]);
                
                // TODO: 设置选项到 MainForm
                // MainForm.Label8.Tag = opts;
                
                // 显示角色创建窗口
                // if MainForm.RollCharacter then ModalResult := mrOk;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void Button2_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void AccessCode_TextChanged(object? sender, EventArgs e)
        {
            int opts = CurrentOpts();
            Select.Enabled = 
                (opts & 32) == 0 &&  // 不是禁用的
                (Servers.Items.Count > 0) &&
                (!AccessCode.Visible || AccessCode.Text != "");
        }

        /// <summary>
        /// 获取当前服务器的选项
        /// </summary>
        private int CurrentOpts()
        {
            if (Servers.SelectedIndex >= 0 && Servers.SelectedIndex < serverOptions.Count)
                return serverOptions[Servers.SelectedIndex];
            return 0;
        }

        /// <summary>
        /// 从服务器获取服务器列表
        /// </summary>
        private async void Fetch(string path)
        {
            Select.Enabled = false;
            Servers.Items.Clear();
            serverNames.Clear();
            serverHosts.Clear();
            serverDescs.Clear();
            serverOptions.Clear();
            
            string caption = "Progress Quest - Select Realm";
            if (!string.IsNullOrEmpty(path))
                caption += " [" + path + "]";
            this.Text = caption;
            
            Desc.Text = "Fetching realm list from server...";
            
            try
            {
                this.Cursor = Cursors.WaitCursor;
                
                // TODO: 实现 HTTP 客户端
                // string url = "http://www.progressquest.com/list.php?" + RevString + "&p=" + path;
                // if (AccessCode.Visible)
                //     url += "&ac=" + UrlEncode(AccessCode.Text);
                // string reply = await HttpClient.DownloadString(url);
                // ParseServerList(reply);
                
                // 暂时使用模拟数据
                await Task.Delay(500);
                ParseServerList("ok|DefaultServer|Server1|0|http://server1.com|Description 1|Server2|0|http://server2.com|Description 2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to Progress Quest server: " + ex.Message, 
                    "Network Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// 解析服务器列表响应
        /// 格式：ok|default|name|opts|host|desc|name|opts|host|desc|...
        /// </summary>
        private void ParseServerList(string body)
        {
            string[] parts = body.Split('|');
            if (parts.Length < 1 || parts[0].ToLower() != "ok")
            {
                MessageBox.Show(body, "Server Response", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.Cancel;
                return;
            }

            int idx = 1;
            string defaultServerName = "";
            if (idx < parts.Length)
            {
                defaultServerName = parts[idx++];
            }

            while (idx + 3 < parts.Length)
            {
                string name = parts[idx++];
                string opts = parts[idx++];
                string host = parts[idx++];
                string desc = parts[idx++];

                serverNames.Add(name);
                serverOptions.Add(int.Parse(opts));
                serverHosts.Add(host);
                serverDescs.Add(desc);
                
                Servers.Items.Add(name);
                
                if (name == defaultServerName)
                    defaultServerIndex = serverNames.Count - 1;
            }

            if (Servers.Items.Count > 0)
            {
                Servers.SelectedIndex = defaultServerIndex >= 0 ? defaultServerIndex : 0;
            }
        }
    }
}
