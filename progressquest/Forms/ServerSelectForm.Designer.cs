namespace progressquest.Forms
{
    partial class ServerSelectForm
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
            components = new System.ComponentModel.Container();
            Servers = new ListBox();
            Label1 = new Label();
            Label2 = new Label();
            Panel1 = new Panel();
            Desc = new RichTextBox();
            SelectButton = new Button();
            Button2 = new Button();
            AccessCode = new TextBox();
            Label3 = new Label();
            Timer1 = new System.Windows.Forms.Timer(components);
            Panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Servers
            // 
            Servers.FormattingEnabled = true;
            Servers.Location = new Point(18, 38);
            Servers.Margin = new Padding(4, 5, 4, 5);
            Servers.Name = "Servers";
            Servers.Size = new Size(298, 244);
            Servers.TabIndex = 0;
            Servers.Click += ServersClick;
            Servers.DoubleClick += ServersDblClick;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(18, 14);
            Label1.Margin = new Padding(4, 0, 4, 0);
            Label1.Name = "Label1";
            Label1.Size = new Size(135, 20);
            Label1.TabIndex = 7;
            Label1.Text = "Available Realms:";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(324, 14);
            Label2.Margin = new Padding(4, 0, 4, 0);
            Label2.Name = "Label2";
            Label2.Size = new Size(97, 20);
            Label2.TabIndex = 6;
            Label2.Text = "Description:";
            // 
            // Panel1
            // 
            Panel1.Controls.Add(Desc);
            Panel1.Location = new Point(324, 39);
            Panel1.Margin = new Padding(4, 5, 4, 5);
            Panel1.Name = "Panel1";
            Panel1.Size = new Size(284, 243);
            Panel1.TabIndex = 2;
            // 
            // Desc
            // 
            Desc.Dock = DockStyle.Fill;
            Desc.Location = new Point(0, 0);
            Desc.Margin = new Padding(4, 5, 4, 5);
            Desc.Name = "Desc";
            Desc.ReadOnly = true;
            Desc.Size = new Size(284, 243);
            Desc.TabIndex = 0;
            Desc.Text = "";
            // 
            // SelectButton
            // 
            SelectButton.Enabled = false;
            SelectButton.Location = new Point(361, 308);
            SelectButton.Margin = new Padding(4, 5, 4, 5);
            SelectButton.Name = "SelectButton";
            SelectButton.Size = new Size(112, 35);
            SelectButton.TabIndex = 3;
            SelectButton.Text = "Select";
            SelectButton.UseVisualStyleBackColor = true;
            SelectButton.Click += SelectClick;
            // 
            // Button2
            // 
            Button2.DialogResult = DialogResult.Cancel;
            Button2.Location = new Point(496, 308);
            Button2.Margin = new Padding(4, 5, 4, 5);
            Button2.Name = "Button2";
            Button2.Size = new Size(112, 35);
            Button2.TabIndex = 4;
            Button2.Text = "Cancel";
            Button2.UseVisualStyleBackColor = true;
            // 
            // AccessCode
            // 
            AccessCode.Location = new Point(18, 312);
            AccessCode.Margin = new Padding(4, 5, 4, 5);
            AccessCode.Name = "AccessCode";
            AccessCode.PasswordChar = '*';
            AccessCode.Size = new Size(294, 27);
            AccessCode.TabIndex = 5;
            AccessCode.Visible = false;
            AccessCode.TextChanged += AccessCodeChange;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Location = new Point(13, 287);
            Label3.Margin = new Padding(4, 0, 4, 0);
            Label3.Name = "Label3";
            Label3.Size = new Size(106, 20);
            Label3.TabIndex = 0;
            Label3.Text = "Access Code:";
            Label3.Visible = false;
            // 
            // Timer1
            // 
            Timer1.Interval = 500;
            Timer1.Tick += Timer1Timer;
            // 
            // ServerSelectForm
            // 
            AcceptButton = SelectButton;
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = Button2;
            ClientSize = new Size(636, 360);
            Controls.Add(Label3);
            Controls.Add(AccessCode);
            Controls.Add(Button2);
            Controls.Add(SelectButton);
            Controls.Add(Panel1);
            Controls.Add(Label2);
            Controls.Add(Label1);
            Controls.Add(Servers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ServerSelectForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Progress Quest - Select Realm";
            Panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListBox Servers;
        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Label Label2;
        private System.Windows.Forms.Panel Panel1;
        private System.Windows.Forms.RichTextBox Desc;
        private System.Windows.Forms.Button SelectButton;
        private System.Windows.Forms.Button Button2;
        private System.Windows.Forms.TextBox AccessCode;
        private System.Windows.Forms.Label Label3;
        private System.Windows.Forms.Timer Timer1;
    }
}
