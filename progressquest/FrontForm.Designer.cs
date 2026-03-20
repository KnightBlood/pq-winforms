namespace progressquest
{
    partial class FrontForm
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
            Panel1 = new Panel();
            Label2 = new Label();
            Panel2 = new Panel();
            Logo = new PictureBox();
            Button1 = new Button();
            Button4 = new Button();
            Button5 = new Button();
            OpenDialog1 = new OpenFileDialog();
            Label3 = new Label();
            HomeLink = new LinkLabel();
            Panel1.SuspendLayout();
            Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Logo).BeginInit();
            SuspendLayout();
            // 
            // Panel1
            // 
            Panel1.BackColor = Color.White;
            Panel1.Controls.Add(Label2);
            Panel1.Controls.Add(Panel2);
            Panel1.Dock = DockStyle.Fill;
            Panel1.Location = new Point(0, 0);
            Panel1.Margin = new Padding(5);
            Panel1.Name = "Panel1";
            Panel1.Size = new Size(678, 392);
            Panel1.TabIndex = 0;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Dock = DockStyle.Bottom;
            Label2.Font = new Font("Microsoft Sans Serif", 8.25F);
            Label2.ForeColor = Color.FromArgb(0, 173, 173, 173);
            Label2.Location = new Point(377, 375);
            Label2.Margin = new Padding(5, 0, 5, 0);
            Label2.Name = "Label2";
            Label2.Size = new Size(249, 17);
            Label2.TabIndex = 4;
            Label2.Text = "© 2002-2022 Eric Fredricksen - v6.4.4";
            Label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Panel2
            // 
            Panel2.Controls.Add(Logo);
            Panel2.Dock = DockStyle.Left;
            Panel2.Location = new Point(0, 0);
            Panel2.Margin = new Padding(5);
            Panel2.Name = "Panel2";
            Panel2.Padding = new Padding(15);
            Panel2.Size = new Size(377, 392);
            Panel2.TabIndex = 0;
            // 
            // Logo
            // 
            Logo.Dock = DockStyle.Fill;
            Logo.Location = new Point(15, 15);
            Logo.Margin = new Padding(5);
            Logo.Name = "Logo";
            Logo.Size = new Size(347, 362);
            Logo.SizeMode = PictureBoxSizeMode.CenterImage;
            Logo.TabIndex = 0;
            Logo.TabStop = false;
            Logo.Click += Logo_Click;
            // 
            // Button1
            // 
            Button1.Location = new Point(405, 46);
            Button1.Margin = new Padding(5);
            Button1.Name = "Button1";
            Button1.Size = new Size(240, 54);
            Button1.TabIndex = 1;
            Button1.Text = "New Game";
            Button1.UseVisualStyleBackColor = true;
            // 
            // Button4
            // 
            Button4.Location = new Point(405, 124);
            Button4.Margin = new Padding(5);
            Button4.Name = "Button4";
            Button4.Size = new Size(240, 54);
            Button4.TabIndex = 2;
            Button4.Text = "Load Game";
            Button4.UseVisualStyleBackColor = true;
            // 
            // Button5
            // 
            Button5.Location = new Point(405, 200);
            Button5.Margin = new Padding(5);
            Button5.Name = "Button5";
            Button5.Size = new Size(240, 54);
            Button5.TabIndex = 3;
            Button5.Text = "Exit";
            Button5.UseVisualStyleBackColor = true;
            // 
            // OpenDialog1
            // 
            OpenDialog1.FileName = "openFileDialog1";
            OpenDialog1.Filter = "Progress Quest Files|*.pq|All Files|*.*";
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            Label3.ForeColor = Color.Navy;
            Label3.Location = new Point(408, 292);
            Label3.Margin = new Padding(5, 0, 5, 0);
            Label3.Name = "Label3";
            Label3.Size = new Size(195, 29);
            Label3.TabIndex = 5;
            Label3.Text = "Progress Quest";
            Label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // HomeLink
            // 
            HomeLink.AutoSize = true;
            HomeLink.Location = new Point(408, 339);
            HomeLink.Margin = new Padding(5, 0, 5, 0);
            HomeLink.Name = "HomeLink";
            HomeLink.Size = new Size(204, 20);
            HomeLink.TabIndex = 6;
            HomeLink.TabStop = true;
            HomeLink.Text = "http://progressquest.com/";
            HomeLink.TextAlign = ContentAlignment.MiddleCenter;
            HomeLink.LinkClicked += HomeLink_LinkClicked;
            // 
            // FrontForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Red;
            ClientSize = new Size(678, 392);
            Controls.Add(HomeLink);
            Controls.Add(Label3);
            Controls.Add(Button5);
            Controls.Add(Button4);
            Controls.Add(Button1);
            Controls.Add(Panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrontForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Progress Quest";
            Panel1.ResumeLayout(false);
            Panel1.PerformLayout();
            Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Logo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel Panel1;
        private Panel Panel2;
        private PictureBox Logo;
        private Button Button1;
        private Button Button4;
        private Button Button5;
        private OpenFileDialog OpenDialog1;
        private Label Label2;
        private Label Label3;
        private LinkLabel HomeLink;
    }
}