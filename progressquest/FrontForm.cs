using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace progressquest
{
    public partial class FrontForm : Form
    {
        public FrontForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // 绑定事件
            Button1.Click += NewGame_Click;
            Button4.Click += LoadGame_Click;
            Button5.Click += Exit_Click;

            // 加载原始 Progress Quest Logo（如果可用）
            // 加载原始 Progress Quest Logo（如果可用）
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string logoPath = Path.Combine(baseDir, "crossed_swords_sm.gif");
                if (!File.Exists(logoPath))
                    logoPath = Path.Combine(baseDir, "swords.gif");
                if (File.Exists(logoPath))
                {
                    Logo.Image = Image.FromFile(logoPath);
                }
            }
            catch
            {
                // 忽略任何加载错误
            }

            // 使用原始的 pq.ico 作为应用程序图标
            try
            {
                string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pq.ico");
                if (File.Exists(iconPath))
                {
                    this.Icon = new Icon(iconPath);
                }
            }
            catch
            {
                // 忽略任何加载错误
            }

            // 设置 Logo 相关参数
            if (Logo != null)
                Logo.WaitOnLoad = false; // 避免加载图像时等待
        }

        private void NewGame_Click(object? sender, EventArgs e)
        {
            // 创建新游戏
            var newGuyForm = new NewGuyForm();
            if (newGuyForm.Go())
            {
                // 如果用户点击了OK，则启动主游戏窗体并传递角色信息
                var mainForm = new MainForm(newGuyForm.Character);
                mainForm.Show();
                this.Hide();

                // 当主窗体关闭时返回到此窗体
                mainForm.FormClosed += (s, args) => this.Show();
            }
        }

        private void LoadGame_Click(object? sender, EventArgs e)
        {
            // 加载游戏
            OpenDialog1.InitialDirectory = Path.GetDirectoryName(Application.ExecutablePath);
            if (OpenDialog1.ShowDialog() == DialogResult.OK)
            {
                string fileName = OpenDialog1.FileName;

                AppSettings.LastSaveFile = fileName;
                AppSettings.Save();

                var mainForm = new MainForm();
                mainForm.LoadGame(fileName);
                mainForm.Show();
                this.Hide();

                // 当主窗体关闭时返回到此窗体
                mainForm.FormClosed += (s, args) => this.Show();
            }
        }

        private void Exit_Click(object? sender, EventArgs e)
        {
            // 退出游戏逻辑
            Application.Exit();
        }

        private void HomeLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // 打开Progress Quest官网 - 使用统一的Navigate方法
            Navigate("http://progressquest.com/");
        }
        
        private void Logo_Click(object sender, EventArgs e)
        {
            // Logo点击事件，打开Progress Quest官网
            Navigate("http://progressquest.com/");
        }
        
        // 实现统一的Navigate方法
        private void Navigate(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open URL: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}