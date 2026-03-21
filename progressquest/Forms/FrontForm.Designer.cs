namespace progressquest.Forms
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
            this.Panel1 = new System.Windows.Forms.Panel();
            this.Button1 = new System.Windows.Forms.Button();
            this.Button2 = new System.Windows.Forms.Button();
            this.Button4 = new System.Windows.Forms.Button();
            this.Button3 = new System.Windows.Forms.Button();
            this.Label2 = new System.Windows.Forms.Label();
            this.Panel2 = new System.Windows.Forms.Panel();
            this.Logo = new System.Windows.Forms.PictureBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.HomeLink = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.OpenDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.Panel1.SuspendLayout();
            this.Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // Panel1
            // 
            this.Panel1.Controls.Add(this.Label2);
            this.Panel1.Controls.Add(this.Button1);
            this.Panel1.Controls.Add(this.Button3);
            this.Panel1.Controls.Add(this.Button2);
            this.Panel1.Controls.Add(this.Button4);
            this.Panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.Panel1.Location = new System.Drawing.Point(253, 0);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(261, 317);
            this.Panel1.TabIndex = 0;
            // 
            // Button1
            // 
            this.Button1.Location = new System.Drawing.Point(28, 48);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(154, 25);
            this.Button1.TabIndex = 0;
            this.Button1.Text = "&New Game (Single player)";
            this.Button1.UseVisualStyleBackColor = true;
            this.Button1.Click += new System.EventHandler(this.Button1Click);
            // 
            // Button3
            // 
            this.Button3.Location = new System.Drawing.Point(28, 85);
            this.Button3.Name = "Button3";
            this.Button3.Size = new System.Drawing.Size(154, 25);
            this.Button3.TabIndex = 1;
            this.Button3.Text = "New Game (&Multiplayer)";
            this.Button3.UseVisualStyleBackColor = true;
            this.Button3.Click += new System.EventHandler(this.Button3Click);
            // 
            // Button2
            // 
            this.Button2.Location = new System.Drawing.Point(28, 122);
            this.Button2.Name = "Button2";
            this.Button2.Size = new System.Drawing.Size(154, 25);
            this.Button2.TabIndex = 2;
            this.Button2.Text = "&Load Game";
            this.Button2.UseVisualStyleBackColor = true;
            this.Button2.Click += new System.EventHandler(this.Button2Click);
            // 
            // Button4
            // 
            this.Button4.Location = new System.Drawing.Point(28, 159);
            this.Button4.Name = "Button4";
            this.Button4.Size = new System.Drawing.Size(154, 25);
            this.Button4.TabIndex = 3;
            this.Button4.Text = "E&xit";
            this.Button4.UseVisualStyleBackColor = true;
            this.Button4.Click += new System.EventHandler(this.Button4Click);
            // 
            // Label2
            // 
            this.Label2.AutoSize = false;
            this.Label2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Label2.Font = new System.Drawing.Font("MS Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.FromArgb(168, 197, 229);
            this.Label2.Location = new System.Drawing.Point(0, 290);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(261, 13);
            this.Label2.TabIndex = 4;
            this.Label2.Text = "© 2002-2022 Eric Fredricksen - v6.4.4";
            this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Panel2
            // 
            this.Panel2.Controls.Add(this.Logo);
            this.Panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.Panel2.Location = new System.Drawing.Point(0, 0);
            this.Panel2.Name = "Panel2";
            this.Panel2.Size = new System.Drawing.Size(253, 317);
            this.Panel2.TabIndex = 1;
            // 
            // Logo
            // 
            this.Logo.Image = null; // TODO: Load actual logo image
            this.Logo.Location = new System.Drawing.Point(10, 10);
            this.Logo.Name = "Logo";
            this.Logo.Size = new System.Drawing.Size(233, 200);
            this.Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Logo.TabIndex = 0;
            this.Logo.TabStop = false;
            this.Logo.Click += new System.EventHandler(this.LogoClick);
            // 
            // HomeLink
            // 
            this.HomeLink.AutoSize = false;
            this.HomeLink.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeLink.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Underline);
            this.HomeLink.ForeColor = System.Drawing.Color.Blue;
            this.HomeLink.Location = new System.Drawing.Point(281, 260);
            this.HomeLink.Name = "HomeLink";
            this.HomeLink.Size = new System.Drawing.Size(172, 23);
            this.HomeLink.TabIndex = 1;
            this.HomeLink.Text = "http://progressquest.com/";
            this.HomeLink.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.HomeLink.Click += new System.EventHandler(this.HomeLinkClick);
            // 
            // Label1
            // 
            this.Label1.Font = new System.Drawing.Font("MS Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.SkyBlue;
            this.Label1.Location = new System.Drawing.Point(281, 290);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(154, 13);
            this.Label1.TabIndex = 2;
            // 
            // OpenDialog1
            // 
            this.OpenDialog1.Filter = "Progress Quest Save Files|*.pq|All Files|*.*";
            this.OpenDialog1.Title = "Load Saved Game";
            // 
            // FrontForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(514, 317);
            this.Controls.Add(this.Panel1);
            this.Controls.Add(this.Panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrontForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Progress Quest";
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            this.Panel2.ResumeLayout(false);
            this.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel Panel1;
        private System.Windows.Forms.Panel Panel2;
        private System.Windows.Forms.Button Button1;
        private System.Windows.Forms.Button Button2;
        private System.Windows.Forms.Button Button4;
        private System.Windows.Forms.Button Button3;
        private System.Windows.Forms.Label Label2;
        private System.Windows.Forms.PictureBox Logo;
        private System.Windows.Forms.Label Label3;
        private System.Windows.Forms.Label HomeLink;
        private System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.OpenFileDialog OpenDialog1;
    }
}
