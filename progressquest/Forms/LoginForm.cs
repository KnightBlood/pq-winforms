using System;
using System.Windows.Forms;
using progressquest.Core;

namespace progressquest.Forms
{
    /// <summary>
    /// 登录窗体
    /// 移植自 Delphi Login.pas
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }
        #region Event Handlers

        private void OKClick(object sender, EventArgs e)
        {
            // TODO: Implement login validation
            if (string.IsNullOrEmpty(User.Text))
            {
                MessageBox.Show("Please enter a user name.");
                User.Focus();
                return;
            }

            if (string.IsNullOrEmpty(Pass.Text))
            {
                MessageBox.Show("Please enter a password.");
                Pass.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        #endregion

        public string GetUserName() => User.Text;
        public string GetPassword() => Pass.Text;
    }
}
