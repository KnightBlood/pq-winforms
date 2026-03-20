namespace progressquest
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
            Select = new Button();
            Button2 = new Button();
            AccessCode = new TextBox();
            Timer1 = new System.Windows.Forms.Timer(components);
            Panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Servers
            // 
            Servers.FormattingEnabled = true;
            Servers.ItemHeight = 15;
            Servers.Location = new Point(12, 27);
            Servers.Name = "Servers";
            Servers.Size = new Size(184, 184);
            Servers.TabIndex = 0;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(12, 9);
            Label1.Name = "Label1";
            Label1.Size = new Size(42, 15);
            Label1.TabIndex = 1;
            Label1.Text = "Realms";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(212, 9);
            Label2.Name = "Label2";
            Label2.Size = new Size(67, 15);
            Label2.TabIndex = 2;
            Label2.Text = "Description";
            // 
            // Panel1
            // 
            Panel1.Controls.Add(Desc);
            Panel1.Location = new Point(212, 27);
            Panel1.Name = "Panel1";
            Panel1.Size = new Size(260, 184);
            Panel1.TabIndex = 3;
            // 
            // Desc
            // 
            Desc.Dock = DockStyle.Fill;
            Desc.Location = new Point(0, 0);
            Desc.Name = "Desc";
            Desc.ReadOnly = true;
            Desc.Size = new Size(260, 184);
            Desc.TabIndex = 0;
            Desc.Text = "";
            // 
            // Select
            // 
            Select.Enabled = false;
            Select.Location = new Point(212, 227);
            Select.Name = "Select";
            Select.Size = new Size(75, 23);
            Select.TabIndex = 4;
            Select.Text = "Select";
            Select.UseVisualStyleBackColor = true;
            // 
            // Button2
            // 
            Button2.DialogResult = DialogResult.Cancel;
            Button2.Location = new Point(305, 227);
            Button2.Name = "Button2";
            Button2.Size = new Size(75, 23);
            Button2.TabIndex = 5;
            Button2.Text = "Cancel";
            Button2.UseVisualStyleBackColor = true;
            // 
            // AccessCode
            // 
            AccessCode.Location = new Point(398, 229);
            AccessCode.Name = "AccessCode";
            AccessCode.PlaceholderText = "Access Code";
            AccessCode.Size = new Size(74, 23);
            AccessCode.TabIndex = 6;
            AccessCode.Visible = false;
            // 
            // Timer1
            // 
            Timer1.Interval = 100;
            // 
            // ServerSelectForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = Button2;
            ClientSize = new Size(484, 262);
            Controls.Add(AccessCode);
            Controls.Add(Button2);
            Controls.Add(Select);
            Controls.Add(Panel1);
            Controls.Add(Label2);
            Controls.Add(Label1);
            Controls.Add(Servers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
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

        private ListBox Servers;
        private Label Label1;
        private Label Label2;
        private Panel Panel1;
        private RichTextBox Desc;
        private new Button Select;  // 'new' to hide inherited Form.Select method
        private Button Button2;
        private TextBox AccessCode;
        private System.Windows.Forms.Timer Timer1;
    }
}
