namespace progressquest
{
    partial class CheatsForm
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
            CheatLevel = new Button();
            CheatQuest = new Button();
            CheatPlot = new Button();
            CheatGold = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(94, 13);
            label1.TabIndex = 0;
            label1.Text = "CHEAT MODE";
            // 
            // CheatLevel
            // 
            CheatLevel.Location = new Point(12, 35);
            CheatLevel.Name = "CheatLevel";
            CheatLevel.Size = new Size(100, 23);
            CheatLevel.TabIndex = 1;
            CheatLevel.Text = "Level Up";
            CheatLevel.UseVisualStyleBackColor = true;
            // 
            // CheatQuest
            // 
            CheatQuest.Location = new Point(12, 64);
            CheatQuest.Name = "CheatQuest";
            CheatQuest.Size = new Size(100, 23);
            CheatQuest.TabIndex = 2;
            CheatQuest.Text = "Finish Quest";
            CheatQuest.UseVisualStyleBackColor = true;
            // 
            // CheatPlot
            // 
            CheatPlot.Location = new Point(12, 93);
            CheatPlot.Name = "CheatPlot";
            CheatPlot.Size = new Size(100, 23);
            CheatPlot.TabIndex = 3;
            CheatPlot.Text = "Finish Plot";
            CheatPlot.UseVisualStyleBackColor = true;
            // 
            // CheatGold
            // 
            CheatGold.Location = new Point(12, 122);
            CheatGold.Name = "CheatGold";
            CheatGold.Size = new Size(100, 23);
            CheatGold.TabIndex = 4;
            CheatGold.Text = "Add Gold";
            CheatGold.UseVisualStyleBackColor = true;
            // 
            // CheatsForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(124, 157);
            Controls.Add(CheatGold);
            Controls.Add(CheatPlot);
            Controls.Add(CheatQuest);
            Controls.Add(CheatLevel);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CheatsForm";
            StartPosition = FormStartPosition.Manual;
            Text = "Cheats";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CheatLevel;
        private Button CheatQuest;
        private Button CheatPlot;
        private Button CheatGold;
        private Label label1;
    }
}
