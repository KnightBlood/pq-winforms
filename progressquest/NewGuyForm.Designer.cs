namespace progressquest
{
    partial class NewGuyForm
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
            Race = new GroupBox();
            Klass = new GroupBox();
            label2 = new Label();
            STR = new Label();
            label3 = new Label();
            CON = new Label();
            label4 = new Label();
            DEX = new Label();
            label5 = new Label();
            INT = new Label();
            label6 = new Label();
            WIS = new Label();
            label7 = new Label();
            CHA = new Label();
            Reroll = new Button();
            groupBox1 = new GroupBox();
            label8 = new Label();
            Total = new Label();
            Unroll = new Button();
            Sold = new Button();
            NameInput = new TextBox();
            nameLabel = new Label();
            accountLabel = new Label();
            AccountInput = new TextBox();
            passwordLabel = new Label();
            PasswordInput = new TextBox();
            GenButton = new Button();
            button2 = new Button();
            
            Race.SuspendLayout();
            Klass.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Race
            // 
            Race.Controls.Clear();
            Race.Location = new Point(8, 48);
            Race.Name = "Race";
            Race.Size = new Size(185, 481);  // 21 个种族 * 20px + padding
            Race.TabIndex = 0;
            Race.TabStop = false;
            Race.Text = "Race";
            // Populate Race radio buttons dynamically
            string[] races = K.Races.ToArray();
            int y = 20;
            foreach (string race in races)
            {
                var rb = new RadioButton
                {
                    Text = race,
                    Location = new Point(10, y),
                    AutoSize = true,
                    TabIndex = (y - 20) / 20,
                    TabStop = true,
                    Checked = (y == 20)
                };
                Race.Controls.Add(rb);
                y += 20;
            }
            // 
            // Klass
            // 
            Klass.Controls.Clear();
            Klass.Location = new Point(200, 48);
            Klass.Name = "Klass";
            Klass.Size = new Size(185, 425);  // 18 个职业 * 20px + padding
            Klass.TabIndex = 1;
            Klass.TabStop = false;
            Klass.Text = "Class";
            // Populate Klass radio buttons dynamically
            string[] classes = K.Klasses.ToArray();
            y = 20;
            foreach (string klass in classes)
            {
                var rb = new RadioButton
                {
                    Text = klass,
                    Location = new Point(10, y),
                    AutoSize = true,
                    TabIndex = (y - 20) / 20,
                    TabStop = true,
                    Checked = (y == 20)
                };
                Klass.Controls.Add(rb);
                y += 20;
            }
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 36);
            label2.Name = "label2";
            label2.Size = new Size(27, 13);
            label2.TabIndex = 2;
            label2.Text = "STR";
            // 
            // STR
            // 
            STR.BorderStyle = BorderStyle.FixedSingle;
            STR.Location = new Point(72, 32);  // 增加与标签的间距
            STR.Name = "STR";
            STR.Size = new Size(37, 21);
            STR.TabIndex = 3;
            STR.Text = "18";
            STR.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 60);
            label3.Name = "label3";
            label3.Size = new Size(29, 13);
            label3.TabIndex = 4;
            label3.Text = "CON";
            // 
            // CON
            // 
            CON.BorderStyle = BorderStyle.FixedSingle;
            CON.Location = new Point(72, 56);  // 增加与标签的间距
            CON.Name = "CON";
            CON.Size = new Size(37, 21);
            CON.TabIndex = 5;
            CON.Text = "18";
            CON.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 84);
            label4.Name = "label4";
            label4.Size = new Size(27, 13);
            label4.TabIndex = 6;
            label4.Text = "DEX";
            // 
            // DEX
            // 
            DEX.BorderStyle = BorderStyle.FixedSingle;
            DEX.Location = new Point(72, 80);  // 增加与标签的间距
            DEX.Name = "DEX";
            DEX.Size = new Size(37, 21);
            DEX.TabIndex = 7;
            DEX.Text = "18";
            DEX.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 108);
            label5.Name = "label5";
            label5.Size = new Size(24, 13);
            label5.TabIndex = 8;
            label5.Text = "INT";
            // 
            // INT
            // 
            INT.BorderStyle = BorderStyle.FixedSingle;
            INT.Location = new Point(72, 104);  // 增加与标签的间距
            INT.Name = "INT";
            INT.Size = new Size(37, 21);
            INT.TabIndex = 9;
            INT.Text = "18";
            INT.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 132);
            label6.Name = "label6";
            label6.Size = new Size(27, 13);
            label6.TabIndex = 10;
            label6.Text = "WIS";
            // 
            // WIS
            // 
            WIS.BorderStyle = BorderStyle.FixedSingle;
            WIS.Location = new Point(72, 128);  // 增加与标签的间距
            WIS.Name = "WIS";
            WIS.Size = new Size(37, 21);
            WIS.TabIndex = 11;
            WIS.Text = "18";
            WIS.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(22, 156);
            label7.Name = "label7";
            label7.Size = new Size(30, 13);
            label7.TabIndex = 12;
            label7.Text = "CHA";
            // 
            // CHA
            // 
            CHA.BorderStyle = BorderStyle.FixedSingle;
            CHA.Location = new Point(72, 152);  // 增加与标签的间距
            CHA.Name = "CHA";
            CHA.Size = new Size(37, 21);
            CHA.TabIndex = 13;
            CHA.Text = "18";
            CHA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Reroll
            // 
            Reroll.Location = new Point(18, 284);
            Reroll.Name = "Reroll";
            Reroll.Size = new Size(75, 25);
            Reroll.TabIndex = 14;
            Reroll.Text = "Roll";
            Reroll.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(Total);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(STR);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(CON);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(DEX);
            groupBox1.Controls.Add(Unroll);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(INT);
            groupBox1.Controls.Add(Reroll);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(WIS);
            groupBox1.Controls.Add(CHA);
            groupBox1.Controls.Add(label7);
            groupBox1.Location = new Point(392, 48);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(130, 365);  // 增加宽度让布局更宽松
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Stats";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(22, 204);
            label8.Name = "label8";
            label8.Size = new Size(34, 13);
            label8.TabIndex = 0;
            label8.Text = "Total";
            // 
            // Total
            // 
            Total.BackColor = Color.White;
            Total.BorderStyle = BorderStyle.FixedSingle;
            Total.Location = new Point(52, 200);
            Total.Name = "Total";
            Total.Size = new Size(37, 21);
            Total.TabIndex = 1;
            Total.Text = "18";
            Total.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Total
            // 
            Total.BackColor = Color.White;
            Total.BorderStyle = BorderStyle.FixedSingle;
            Total.Location = new Point(72, 200);  // 增加与标签的间距
            Total.Name = "Total";
            Total.Size = new Size(37, 21);
            Total.TabIndex = 1;
            Total.Text = "18";
            Total.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(22, 200);  // 与 Delphi 一致
            label8.Name = "label8";
            label8.Size = new Size(34, 13);
            label8.TabIndex = 0;
            label8.Text = "Total";
            // 
            // Reroll
            // 
            Reroll.Location = new Point(18, 284);  // 与 Delphi 一致
            Reroll.Name = "Reroll";
            Reroll.Size = new Size(75, 25);
            Reroll.TabIndex = 14;
            Reroll.Text = "Roll";
            Reroll.UseVisualStyleBackColor = true;
            // 
            // Unroll
            // 
            Unroll.Enabled = false;
            Unroll.Location = new Point(18, 316);  // 与 Delphi 一致
            Unroll.Name = "Unroll";
            Unroll.Size = new Size(75, 25);
            Unroll.TabIndex = 17;
            Unroll.Text = "Unroll";
            Unroll.UseVisualStyleBackColor = true;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 578);  // 调整窗体高度以适应所有种族和职业
            // 
            NameInput.Location = new Point(8, 20);
            NameInput.MaxLength = 30;
            NameInput.Name = "NameInput";
            NameInput.Size = new Size(165, 21);
            NameInput.TabIndex = 18;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(8, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(38, 13);
            nameLabel.TabIndex = 19;
            nameLabel.Text = "Name";
            // 
            // accountLabel
            // 
            accountLabel.AutoSize = true;
            accountLabel.Location = new Point(200, 0);
            accountLabel.Name = "accountLabel";
            accountLabel.Size = new Size(46, 13);
            accountLabel.TabIndex = 20;
            accountLabel.Text = "Account";
            accountLabel.Visible = false;
            // 
            // AccountInput
            // 
            AccountInput.Location = new Point(200, 20);
            AccountInput.Name = "AccountInput";
            AccountInput.Size = new Size(185, 21);
            AccountInput.TabIndex = 21;
            AccountInput.Visible = false;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(392, 0);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(53, 13);
            passwordLabel.TabIndex = 22;
            passwordLabel.Text = "Password";
            passwordLabel.Visible = false;
            // 
            // PasswordInput
            // 
            PasswordInput.Location = new Point(392, 20);
            PasswordInput.Name = "PasswordInput";
            PasswordInput.PasswordChar = '*';
            PasswordInput.Size = new Size(109, 21);
            PasswordInput.TabIndex = 23;
            PasswordInput.UseSystemPasswordChar = true;
            PasswordInput.Visible = false;
            // 
            // GenButton
            // 
            GenButton.Location = new Point(176, 20);
            GenButton.Name = "GenButton";
            GenButton.Size = new Size(17, 22);
            GenButton.TabIndex = 24;
            GenButton.Text = "?";
            GenButton.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.DialogResult = DialogResult.Cancel;
            button2.Location = new Point(426, 540);
            button2.Name = "button2";
            button2.Size = new Size(75, 25);
            button2.TabIndex = 25;
            button2.Text = "Cancel";
            button2.UseVisualStyleBackColor = true;
            // 
            // Sold
            // 
            Sold.Location = new Point(342, 540);
            Sold.Name = "Sold";
            Sold.Size = new Size(75, 25);
            Sold.TabIndex = 16;
            Sold.Text = "Sold!";
            Sold.UseVisualStyleBackColor = true;
            // 
            // NewGuyForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 578);  // 调整窗体高度以适应所有种族和职业
            Controls.Add(button2);
            Controls.Add(GenButton);
            Controls.Add(PasswordInput);
            Controls.Add(passwordLabel);
            Controls.Add(AccountInput);
            Controls.Add(accountLabel);
            Controls.Add(nameLabel);
            Controls.Add(NameInput);
            Controls.Add(Sold);
            Controls.Add(groupBox1);
            Controls.Add(Klass);
            Controls.Add(Race);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewGuyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Progress Quest - New Character";
            TopMost = false;
            Race.ResumeLayout(false);
            Klass.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox Race;
#pragma warning disable CS0169 // Field is never used
        private RadioButton RaceOptions;
#pragma warning restore CS0169
        private GroupBox Klass;
#pragma warning disable CS0169 // Field is never used
        private RadioButton ClassOptions;
#pragma warning restore CS0169
        private Label label2;
        private Label STR;  // Changed from Panel to Label
        private Label label3;
        private Label CON;  // Changed from Panel to Label
        private Label label4;
        private Label DEX;  // Changed from Panel to Label
        private Label label5;
        private Label INT;  // Changed from Panel to Label
        private Label label6;
        private Label WIS;  // Changed from Panel to Label
        private Label label7;
        private Label CHA;  // Changed from Panel to Label
        private Button Reroll;
        private GroupBox groupBox1;
        private Label label8;
        private Label Total;  // Changed from Panel to Label
        private Button Sold;
        private Button Unroll;
        private TextBox NameInput;
        private Label nameLabel;
        private Label accountLabel;
        private TextBox AccountInput;
        private Label passwordLabel;
        private TextBox PasswordInput;
        private Button GenButton;
        private Button button2;
    }
}