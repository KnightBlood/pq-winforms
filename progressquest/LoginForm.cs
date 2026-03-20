using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace progressquest
{
    /// <summary>
    /// 登录窗体 - 对应 Delphi 的 TLoginForm
    /// 用于输入账号密码进行在线游戏
    /// </summary>
    public partial class LoginForm : Form
    {
        private MainForm mainForm;

        public LoginForm(MainForm owner)
        {
            InitializeComponent();
            mainForm = owner;

            // 绑定事件
            Login.Click += Login_Click;
            Button1.Click += Button1_Click;
            Account.TextChanged += Account_TextChanged;
            Password.TextChanged += Password_TextChanged;
            Label2.Click += Label2_Click;
        }

        private void Label2_Click(object? sender, EventArgs e)
        {
            // 打开官网链接
            try
            {
                System.Diagnostics.Process.Start(new ProcessStartInfo
                {
                    FileName = "http://www.progressquest.com",
                    UseShellExecute = true
                });
            }
            catch { /* 忽略错误 */ }
        }

        private void Account_TextChanged(object? sender, EventArgs e)
        {
            UpdateLoginButton();
        }

        private void Password_TextChanged(object? sender, EventArgs e)
        {
            UpdateLoginButton();
        }

        private void UpdateLoginButton()
        {
            Login.Enabled = !string.IsNullOrEmpty(Account.Text) && 
                           !string.IsNullOrEmpty(Password.Text);
        }

        private void Login_Click(object? sender, EventArgs e)
        {
            // 保存账号密码到 MainForm
            mainForm.SetLogin(Account.Text);
            mainForm.SetPassword(Password.Text);
            
            // 打开服务器选择窗口
            using (var serverSelect = new ServerSelectForm(mainForm))
            {
                if (serverSelect.Go())
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        private void Button1_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// 打开登录窗口并返回结果
        /// </summary>
        public bool Go()
        {
            return ShowDialog() == DialogResult.OK;
        }
    }
}
