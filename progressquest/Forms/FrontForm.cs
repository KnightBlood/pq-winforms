using System;
using System.Windows.Forms;
using System.Drawing;

namespace progressquest.Forms
{
    /// <summary>
    /// 欢迎窗体
    /// 移植自 Delphi Front.pas
    /// </summary>
    public partial class FrontForm : Form
    {
        public FrontForm()
        {
            InitializeComponent();
        }

        #region Event Handlers

        private bool _buttonClicked = false;

        private void Button1Click(object sender, EventArgs e)
        {
            // 防止重复点击
            if (_buttonClicked) return;
            _buttonClicked = true;
            
            this.DialogResult = DialogResult.OK;
        }

        private void Button3Click(object sender, EventArgs e)
        {
            // 防止重复点击
            if (_buttonClicked) return;
            _buttonClicked = true;
            
            // 打开服务器选择窗口
            using (var serverSelectForm = new ServerSelectForm())
            {
                if (serverSelectForm.Go())
                {
                    // 保存选中的服务器信息
                    // TODO: 实现多人游戏角色创建
                    MessageBox.Show($"Selected server: {serverSelectForm.SelectedServer}\nHost: {serverSelectForm.SelectedHost}\n\nMultiplayer character creation will be implemented in a future update.", 
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void Button2Click(object sender, EventArgs e)
        {
            if (OpenDialog1.ShowDialog() == DialogResult.OK)
            {
                this.DialogResult = DialogResult.Retry;
            }
        }

        private void Button4Click(object sender, EventArgs e)
        {
            // 退出程序 - 设置 Cancel  DialogResult
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void HomeLinkClick(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://progressquest.com/");
        }

        private void LogoClick(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://progressquest.com/");
        }

        #endregion
    }
}
