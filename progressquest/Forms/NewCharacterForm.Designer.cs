namespace progressquest.Forms
{
    partial class NewCharacterForm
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
            RaceList = new ListBox();
            Klass = new GroupBox();
            KlassList = new ListBox();
            GroupBox1 = new GroupBox();
            Label2 = new Label();
            STR = new Panel();
            Label3 = new Label();
            CON = new Panel();
            Label4 = new Label();
            DEX = new Panel();
            Label5 = new Label();
            INT = new Panel();
            Label6 = new Label();
            WIS = new Panel();
            Label7 = new Label();
            CHA = new Panel();
            Label8 = new Label();
            Total = new Panel();
            Label9 = new Label();
            Reroll = new Button();
            Unroll = new Button();
            Label1 = new Label();
            NameEdit = new TextBox();
            Gen = new Button();
            Sold = new Button();
            Button2 = new Button();
            Account = new TextBox();
            Password = new TextBox();
            OldRolls = new ListBox();
            Race.SuspendLayout();
            Klass.SuspendLayout();
            GroupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Race
            // 
            Race.Controls.Add(RaceList);
            Race.Location = new Point(12, 53);
            Race.Margin = new Padding(4, 5, 4, 5);
            Race.Name = "Race";
            Race.Padding = new Padding(4, 5, 4, 5);
            Race.Size = new Size(278, 551);
            Race.TabIndex = 0;
            Race.TabStop = false;
            Race.Text = "Race";
            // 
            // RaceList
            // 
            RaceList.Dock = DockStyle.Fill;
            RaceList.FormattingEnabled = true;
            RaceList.Location = new Point(4, 25);
            RaceList.Margin = new Padding(4, 5, 4, 5);
            RaceList.Name = "RaceList";
            RaceList.Size = new Size(270, 521);
            RaceList.TabIndex = 0;
            // 
            // Klass
            // 
            Klass.Controls.Add(KlassList);
            Klass.Location = new Point(300, 53);
            Klass.Margin = new Padding(4, 5, 4, 5);
            Klass.Name = "Klass";
            Klass.Padding = new Padding(4, 5, 4, 5);
            Klass.Size = new Size(278, 551);
            Klass.TabIndex = 1;
            Klass.TabStop = false;
            Klass.Text = "Class";
            // 
            // KlassList
            // 
            KlassList.Dock = DockStyle.Fill;
            KlassList.FormattingEnabled = true;
            KlassList.Location = new Point(4, 25);
            KlassList.Margin = new Padding(4, 5, 4, 5);
            KlassList.Name = "KlassList";
            KlassList.Size = new Size(270, 521);
            KlassList.TabIndex = 0;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(Label2);
            GroupBox1.Controls.Add(STR);
            GroupBox1.Controls.Add(OldRolls);
            GroupBox1.Controls.Add(Label3);
            GroupBox1.Controls.Add(CON);
            GroupBox1.Controls.Add(Label4);
            GroupBox1.Controls.Add(Unroll);
            GroupBox1.Controls.Add(DEX);
            GroupBox1.Controls.Add(Reroll);
            GroupBox1.Controls.Add(Label5);
            GroupBox1.Controls.Add(INT);
            GroupBox1.Controls.Add(Label6);
            GroupBox1.Controls.Add(WIS);
            GroupBox1.Controls.Add(Label7);
            GroupBox1.Controls.Add(CHA);
            GroupBox1.Controls.Add(Label8);
            GroupBox1.Controls.Add(Total);
            GroupBox1.Controls.Add(Label9);
            GroupBox1.Location = new Point(588, 53);
            GroupBox1.Margin = new Padding(4, 5, 4, 5);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Padding = new Padding(4, 5, 4, 5);
            GroupBox1.Size = new Size(164, 551);
            GroupBox1.TabIndex = 2;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Stats";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(8, 15);
            Label2.Margin = new Padding(4, 0, 4, 0);
            Label2.Name = "Label2";
            Label2.Size = new Size(37, 20);
            Label2.TabIndex = 0;
            Label2.Text = "STR";
            // 
            // STR
            // 
            STR.BorderStyle = BorderStyle.FixedSingle;
            STR.Location = new Point(68, 9);
            STR.Margin = new Padding(4, 5, 4, 5);
            STR.Name = "STR";
            STR.Size = new Size(54, 31);
            STR.TabIndex = 1;
            STR.Paint += StatPanel_Paint;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Location = new Point(8, 52);
            Label3.Margin = new Padding(4, 0, 4, 0);
            Label3.Name = "Label3";
            Label3.Size = new Size(43, 20);
            Label3.TabIndex = 2;
            Label3.Text = "CON";
            // 
            // CON
            // 
            CON.BorderStyle = BorderStyle.FixedSingle;
            CON.Location = new Point(68, 46);
            CON.Margin = new Padding(4, 5, 4, 5);
            CON.Name = "CON";
            CON.Size = new Size(54, 31);
            CON.TabIndex = 3;
            CON.Paint += StatPanel_Paint;
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.Location = new Point(8, 89);
            Label4.Margin = new Padding(4, 0, 4, 0);
            Label4.Name = "Label4";
            Label4.Size = new Size(38, 20);
            Label4.TabIndex = 4;
            Label4.Text = "DEX";
            // 
            // DEX
            // 
            DEX.BorderStyle = BorderStyle.FixedSingle;
            DEX.Location = new Point(68, 83);
            DEX.Margin = new Padding(4, 5, 4, 5);
            DEX.Name = "DEX";
            DEX.Size = new Size(54, 31);
            DEX.TabIndex = 5;
            DEX.Paint += StatPanel_Paint;
            // 
            // Label5
            // 
            Label5.AutoSize = true;
            Label5.Location = new Point(8, 126);
            Label5.Margin = new Padding(4, 0, 4, 0);
            Label5.Name = "Label5";
            Label5.Size = new Size(34, 20);
            Label5.TabIndex = 6;
            Label5.Text = "INT";
            // 
            // INT
            // 
            INT.BorderStyle = BorderStyle.FixedSingle;
            INT.Location = new Point(68, 120);
            INT.Margin = new Padding(4, 5, 4, 5);
            INT.Name = "INT";
            INT.Size = new Size(54, 31);
            INT.TabIndex = 7;
            INT.Paint += StatPanel_Paint;
            // 
            // Label6
            // 
            Label6.AutoSize = true;
            Label6.Location = new Point(8, 163);
            Label6.Margin = new Padding(4, 0, 4, 0);
            Label6.Name = "Label6";
            Label6.Size = new Size(37, 20);
            Label6.TabIndex = 8;
            Label6.Text = "WIS";
            // 
            // WIS
            // 
            WIS.BorderStyle = BorderStyle.FixedSingle;
            WIS.Location = new Point(68, 157);
            WIS.Margin = new Padding(4, 5, 4, 5);
            WIS.Name = "WIS";
            WIS.Size = new Size(54, 31);
            WIS.TabIndex = 9;
            WIS.Paint += StatPanel_Paint;
            // 
            // Label7
            // 
            Label7.AutoSize = true;
            Label7.Location = new Point(8, 200);
            Label7.Margin = new Padding(4, 0, 4, 0);
            Label7.Name = "Label7";
            Label7.Size = new Size(42, 20);
            Label7.TabIndex = 10;
            Label7.Text = "CHA";
            // 
            // CHA
            // 
            CHA.BorderStyle = BorderStyle.FixedSingle;
            CHA.Location = new Point(68, 194);
            CHA.Margin = new Padding(4, 5, 4, 5);
            CHA.Name = "CHA";
            CHA.Size = new Size(54, 31);
            CHA.TabIndex = 11;
            CHA.Paint += StatPanel_Paint;
            // 
            // Label8
            // 
            Label8.Location = new Point(0, 0);
            Label8.Margin = new Padding(4, 0, 4, 0);
            Label8.Name = "Label8";
            Label8.Size = new Size(150, 35);
            Label8.TabIndex = 12;
            // 
            // Total
            // 
            Total.BackColor = Color.White;
            Total.BorderStyle = BorderStyle.FixedSingle;
            Total.Location = new Point(68, 268);
            Total.Margin = new Padding(4, 5, 4, 5);
            Total.Name = "Total";
            Total.Size = new Size(54, 31);
            Total.TabIndex = 13;
            Total.Paint += StatPanel_Paint;
            // 
            // Label9
            // 
            Label9.AutoSize = true;
            Label9.Location = new Point(8, 274);
            Label9.Margin = new Padding(4, 0, 4, 0);
            Label9.Name = "Label9";
            Label9.Size = new Size(46, 20);
            Label9.TabIndex = 12;
            Label9.Text = "Total";
            // 
            // Reroll
            // 
            Reroll.Location = new Point(22, 415);
            Reroll.Margin = new Padding(4, 5, 4, 5);
            Reroll.Name = "Reroll";
            Reroll.Size = new Size(112, 38);
            Reroll.TabIndex = 4;
            Reroll.Text = "Roll";
            Reroll.UseVisualStyleBackColor = true;
            Reroll.Click += RerollClick;
            // 
            // Unroll
            // 
            Unroll.Enabled = false;
            Unroll.Location = new Point(22, 464);
            Unroll.Margin = new Padding(4, 5, 4, 5);
            Unroll.Name = "Unroll";
            Unroll.Size = new Size(112, 38);
            Unroll.TabIndex = 5;
            Unroll.Text = "Unroll";
            Unroll.UseVisualStyleBackColor = true;
            Unroll.Click += UnrollClick;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(18, 16);
            Label1.Margin = new Padding(4, 0, 4, 0);
            Label1.Name = "Label1";
            Label1.Size = new Size(56, 20);
            Label1.TabIndex = 3;
            Label1.Text = "Name:";
            // 
            // NameEdit
            // 
            NameEdit.Location = new Point(12, 14);
            NameEdit.Margin = new Padding(4, 5, 4, 5);
            NameEdit.MaxLength = 30;
            NameEdit.Name = "NameEdit";
            NameEdit.Size = new Size(246, 27);
            NameEdit.TabIndex = 0;
            // 
            // Gen
            // 
            Gen.Location = new Point(264, 14);
            Gen.Margin = new Padding(4, 5, 4, 5);
            Gen.Name = "Gen";
            Gen.Size = new Size(38, 24);
            Gen.TabIndex = 1;
            Gen.Text = "?";
            Gen.UseVisualStyleBackColor = true;
            Gen.Click += GenClick;
            // 
            // Sold
            // 
            Sold.Location = new Point(513, 631);
            Sold.Margin = new Padding(4, 5, 4, 5);
            Sold.Name = "Sold";
            Sold.Size = new Size(112, 27);
            Sold.TabIndex = 2;
            Sold.Text = "Sold!";
            Sold.UseVisualStyleBackColor = true;
            Sold.Click += SoldClick;
            // 
            // Button2
            // 
            Button2.DialogResult = DialogResult.Cancel;
            Button2.Location = new Point(639, 631);
            Button2.Margin = new Padding(4, 5, 4, 5);
            Button2.Name = "Button2";
            Button2.Size = new Size(112, 27);
            Button2.TabIndex = 3;
            Button2.Text = "Cancel";
            Button2.UseVisualStyleBackColor = true;
            // 
            // Account
            // 
            Account.Location = new Point(300, 14);
            Account.Margin = new Padding(4, 5, 4, 5);
            Account.Name = "Account";
            Account.Size = new Size(276, 27);
            Account.TabIndex = 7;
            Account.Visible = false;
            // 
            // Password
            // 
            Password.Location = new Point(588, 14);
            Password.Margin = new Padding(4, 5, 4, 5);
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.Size = new Size(162, 27);
            Password.TabIndex = 8;
            Password.Visible = false;
            // 
            // OldRolls
            // 
            OldRolls.FormattingEnabled = true;
            OldRolls.Location = new Point(8, 309);
            OldRolls.Margin = new Padding(4, 5, 4, 5);
            OldRolls.Name = "OldRolls";
            OldRolls.Size = new Size(154, 104);
            OldRolls.TabIndex = 6;
            OldRolls.Visible = false;
            // 
            // NewCharacterForm
            // 
            AcceptButton = Sold;
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = Button2;
            ClientSize = new Size(764, 679);
            Controls.Add(Password);
            Controls.Add(Account);
            Controls.Add(Button2);
            Controls.Add(Sold);
            Controls.Add(Gen);
            Controls.Add(NameEdit);
            Controls.Add(Label1);
            Controls.Add(GroupBox1);
            Controls.Add(Klass);
            Controls.Add(Race);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewCharacterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Progress Quest - New Character";
            Race.ResumeLayout(false);
            Klass.ResumeLayout(false);
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.GroupBox Race;
        private System.Windows.Forms.ListBox RaceList;
        private System.Windows.Forms.GroupBox Klass;
        private System.Windows.Forms.ListBox KlassList;
        private System.Windows.Forms.GroupBox GroupBox1;
        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.TextBox NameEdit;
        private System.Windows.Forms.Button Gen;
        private System.Windows.Forms.Button Sold;
        private System.Windows.Forms.Button Button2;
        private System.Windows.Forms.Label Label2;
        private System.Windows.Forms.Panel STR;
        private System.Windows.Forms.Label Label3;
        private System.Windows.Forms.Panel CON;
        private System.Windows.Forms.Label Label4;
        private System.Windows.Forms.Panel DEX;
        private System.Windows.Forms.Label Label5;
        private System.Windows.Forms.Panel INT;
        private System.Windows.Forms.Label Label6;
        private System.Windows.Forms.Panel WIS;
        private System.Windows.Forms.Label Label7;
        private System.Windows.Forms.Panel CHA;
        private System.Windows.Forms.Label Label8;
        private System.Windows.Forms.Panel Total;
        private System.Windows.Forms.Label Label9;
        private System.Windows.Forms.Button Reroll;
        private System.Windows.Forms.Button Unroll;
        private System.Windows.Forms.TextBox Account;
        private System.Windows.Forms.TextBox Password;
        private ListBox OldRolls;
    }

    #endregion
}