namespace progressquest
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            GroupBox1 = new GroupBox();
            Label2 = new Label();
            Login = new Button();
            Button1 = new Button();
            GroupBox2 = new GroupBox();
            Password = new TextBox();
            Account = new TextBox();
            Label3 = new Label();
            GroupBox3 = new GroupBox();
            GroupBox1.SuspendLayout();
            GroupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(Label2);
            GroupBox1.Location = new Point(12, 12);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(260, 50);
            GroupBox1.TabIndex = 0;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Progress Quest";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Cursor = Cursors.Hand;
            Label2.ForeColor = Color.Blue;
            Label2.Location = new Point(6, 20);
            Label2.Name = "Label2";
            Label2.Size = new Size(180, 15);
            Label2.TabIndex = 0;
            Label2.Text = "www.progressquest.com";
            // 
            // Login
            // 
            Login.Enabled = false;
            Login.Location = new Point(12, 180);
            Login.Name = "Login";
            Login.Size = new Size(75, 23);
            Login.TabIndex = 1;
            Login.Text = "Login";
            Login.UseVisualStyleBackColor = true;
            // 
            // Button1
            // 
            Button1.DialogResult = DialogResult.Cancel;
            Button1.Location = new Point(105, 180);
            Button1.Name = "Button1";
            Button1.Size = new Size(75, 23);
            Button1.TabIndex = 2;
            Button1.Text = "Cancel";
            Button1.UseVisualStyleBackColor = true;
            // 
            // GroupBox2
            // 
            GroupBox2.Controls.Add(Password);
            GroupBox2.Controls.Add(Account);
            GroupBox2.Location = new Point(12, 68);
            GroupBox2.Name = "GroupBox2";
            GroupBox2.Size = new Size(260, 100);
            GroupBox2.TabIndex = 3;
            GroupBox2.TabStop = false;
            GroupBox2.Text = "Account Information";
            // 
            // Password
            // 
            Password.Location = new Point(6, 58);
            Password.MaxLength = 50;
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.PlaceholderText = "Password";
            Password.Size = new Size(248, 23);
            Password.TabIndex = 1;
            Password.UseSystemPasswordChar = true;
            // 
            // Account
            // 
            Account.Location = new Point(6, 29);
            Account.MaxLength = 50;
            Account.Name = "Account";
            Account.PlaceholderText = "Account Name";
            Account.Size = new Size(248, 23);
            Account.TabIndex = 0;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Location = new Point(12, 50);
            Label3.Name = "Label3";
            Label3.Size = new Size(247, 15);
            Label3.TabIndex = 4;
            Label3.Text = "Enter your Progress Quest account information";
            // 
            // GroupBox3
            // 
            GroupBox3.Location = new Point(12, 171);
            GroupBox3.Name = "GroupBox3";
            GroupBox3.Size = new Size(200, 100);
            GroupBox3.TabIndex = 5;
            GroupBox3.TabStop = false;
            GroupBox3.Text = "GroupBox3";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = Button1;
            ClientSize = new Size(284, 215);
            Controls.Add(GroupBox3);
            Controls.Add(Label3);
            Controls.Add(GroupBox2);
            Controls.Add(Button1);
            Controls.Add(Login);
            Controls.Add(GroupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Progress Quest - Login";
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            GroupBox2.ResumeLayout(false);
            GroupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox GroupBox1;
        private Label Label2;
        private Button Login;
        private Button Button1;
        private GroupBox GroupBox2;
        private TextBox Password;
        private TextBox Account;
        private Label Label3;
        private GroupBox GroupBox3;
    }
}
