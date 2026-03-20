namespace progressquest
{
    partial class MainForm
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
            Panel1 = new Panel();
            Label1 = new Label();
            Traits = new ListView();
            Stats = new ListView();
            Label6 = new Label();
            ExpBar = new ProgressBar();
            Label4 = new Label();
            Spells = new ListView();
            Cheats = new Panel();
            CashIn = new Button();
            Button1 = new Button();
            FinishQuest = new Button();
            Button3 = new Button();
            CheatPlot = new Button();
            Panel3 = new Panel();
            Label2 = new Label();
            Plots = new CheckedListBox();
            PlotBar = new ProgressBar();
            Label3 = new Label();
            Quests = new CheckedListBox();
            QuestBar = new ProgressBar();
            Panel2 = new Panel();
            Label8 = new Label();
            Equips = new ListView();
            InventoryLabelAlsoGameStyle = new Label();
            Inventory = new ListView();
            Label7 = new Label();
            EncumBar = new ProgressBar();
            vars = new Panel();
            fTask = new Label();
            fQuest = new Label();
            fQueue = new ListBox();
            // status labels (initialized so they can be shown and bound to CharacterData)
            HPStatusLabel = new Label();
            MPStatusLabel = new Label();
            GoldStatusLabel = new Label();
            ExpStatusLabel = new Label();
            Panel4 = new Panel();
            Kill = new StatusStrip();
            TaskBar = new ProgressBar();
            Timer1 = new System.Windows.Forms.Timer(components);
            ImageList1 = new ImageList(components);
            SuspendLayout();
            
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(674, 479);
            // Add panels in correct order for Dock layout: Fill first, then Left/Right, then Bottom
            Controls.Add(Panel2);  // Fill (center) - added first, occupies center space
            Controls.Add(Panel1);  // Left (left side)
            Controls.Add(Panel3);  // Right (right side)
            Controls.Add(Panel4);  // Bottom (bottom status bar)
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Progress Quest";
            FormClosing += MainForm_FormClosing;
            
            // 
            // Panel1
            // 
            // WinForms Dock layout: Add Fill first, then Bottom, then Top controls in REVERSE visual order (bottom to top)
            // Lazarus Top values: Label1(1), Traits(14), Stats(93), Label6(229), ExpBar(242), Label4(258), Spells(271)
            Panel1.Controls.Clear();
            Panel1.Controls.Add(Spells);   // Fill (alClient) - fills remaining space
            Panel1.Controls.Add(Cheats);   // Bottom (alBottom)
            Panel1.Controls.Add(Label4);   // Spell Book (Top, Y=258)
            Panel1.Controls.Add(ExpBar);   // ExpBar (Top, Y=242)
            Panel1.Controls.Add(Label6);   // Experience label (Top, Y=229)
            Panel1.Controls.Add(Stats);    // Stats (Top, Y=93)
            Panel1.Controls.Add(Traits);   // Traits (Top, Y=14)
            Panel1.Controls.Add(Label1);   // Character Sheet (Top, Y=1) - added LAST, appears at top
            Panel1.Dock = DockStyle.Left;
            Panel1.Location = new Point(0, 0);
            Panel1.Name = "Panel1";
            Panel1.Size = new Size(200, 444);
            Panel1.TabIndex = 0;
            // No Padding - matches Delphi/Lazarus
            
            // 
            // Label1
            // 
            Label1.Dock = DockStyle.Top;
            Label1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label1.Location = new Point(1, 1);
            Label1.Name = "Label1";
            Label1.Size = new Size(198, 13);
            Label1.TabIndex = 0;
            Label1.Text = "Character Sheet";
            
            // 
            // Traits
            // 
            Traits.Columns.AddRange(new ColumnHeader[] { new ColumnHeader() { Text = "Trait", Width = 60 }, new ColumnHeader() { Text = "Value", Width = 120 } });
            Traits.Dock = DockStyle.Top;
            Traits.FullRowSelect = true;
            Traits.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Traits.HideSelection = false;
            Traits.Location = new Point(1, 14);
            Traits.MultiSelect = true;
            Traits.Name = "Traits";
            Traits.ShowItemToolTips = true;
            Traits.Size = new Size(198, 79);
            Traits.TabIndex = 1;
            Traits.UseCompatibleStateImageBehavior = false;
            Traits.View = View.Details;
            
            // 
            // Stats
            // 
            Stats.Columns.AddRange(new ColumnHeader[] { new ColumnHeader() { Text = "Stat", Width = 60 }, new ColumnHeader() { Text = "Value", Width = 120 } });
            Stats.Dock = DockStyle.Top;
            Stats.FullRowSelect = true;
            Stats.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Stats.HideSelection = false;
            Stats.Location = new Point(1, 93);
            Stats.MultiSelect = true;
            Stats.Name = "Stats";
            Stats.ShowItemToolTips = true;
            Stats.Size = new Size(198, 136);
            Stats.TabIndex = 2;
            Stats.UseCompatibleStateImageBehavior = false;
            Stats.View = View.Details;
            
            // 
            // Label6
            // 
            Label6.Dock = DockStyle.Top;
            Label6.Location = new Point(1, 229);
            Label6.Name = "Label6";
            Label6.Size = new Size(198, 13);
            Label6.TabIndex = 3;
            Label6.Text = "Experience";
            
            // 
            // ExpBar
            // 
            ExpBar.Dock = DockStyle.Top;
            ExpBar.Location = new Point(1, 242);
            ExpBar.Maximum = 100;
            ExpBar.Name = "ExpBar";
            ExpBar.Size = new Size(198, 16);
            ExpBar.TabIndex = 4;
            
            // 
            // Label4
            // 
            Label4.Dock = DockStyle.Top;
            Label4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label4.Location = new Point(1, 258);
            Label4.Name = "Label4";
            Label4.Size = new Size(198, 13);
            Label4.TabIndex = 5;
            Label4.Text = "Spell Book";
            
            // 
            // Spells
            // 
            Spells.Columns.AddRange(new ColumnHeader[] { new ColumnHeader() { Text = "Spell", Width = 120 }, new ColumnHeader() { Text = "Level", Width = 60, TextAlign = HorizontalAlignment.Right } });
            Spells.Dock = DockStyle.Fill;  // Fill takes all remaining space after Top/Bottom controls
            Spells.FullRowSelect = true;
            Spells.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Spells.HideSelection = false;
            Spells.Location = new Point(1, 271);
            Spells.MultiSelect = true;
            Spells.Name = "Spells";
            Spells.ShowItemToolTips = true;
            Spells.Size = new Size(198, 140);
            Spells.TabIndex = 6;
            Spells.UseCompatibleStateImageBehavior = false;
            Spells.View = View.Details;
            
            // 
            // Cheats
            // 
            Cheats.Controls.Add(Button1);
            Cheats.Controls.Add(CashIn);
            Cheats.Controls.Add(CheatPlot);
            Cheats.Controls.Add(FinishQuest);
            Cheats.Controls.Add(Button3);
            Cheats.Dock = DockStyle.Bottom;
            Cheats.Location = new Point(1, 411);
            Cheats.Name = "Cheats";
            Cheats.Size = new Size(198, 32);
            Cheats.TabIndex = 7;
            Cheats.Visible = false;
            
            // 
            // CashIn
            // 
            CashIn.Location = new Point(32, 4);
            CashIn.Name = "CashIn";
            CashIn.Size = new Size(25, 25);
            CashIn.TabIndex = 1;
            CashIn.Text = "$";
            CashIn.UseVisualStyleBackColor = true;
            
            // 
            // Button1
            // 
            Button1.Location = new Point(4, 4);
            Button1.Name = "Button1";
            Button1.Size = new Size(25, 25);
            Button1.TabIndex = 0;
            Button1.Text = "L+1";
            Button1.UseVisualStyleBackColor = true;
            
            // 
            // FinishQuest
            // 
            FinishQuest.Location = new Point(92, 4);
            FinishQuest.Name = "FinishQuest";
            FinishQuest.Size = new Size(27, 25);
            FinishQuest.TabIndex = 2;
            FinishQuest.Text = "Q!";
            FinishQuest.UseVisualStyleBackColor = true;
            
            // 
            // Button3
            // 
            Button3.Location = new Point(124, 4);
            Button3.Name = "Button3";
            Button3.Size = new Size(27, 25);
            Button3.TabIndex = 3;
            Button3.Text = "X!";
            Button3.UseVisualStyleBackColor = true;
            
            // 
            // CheatPlot
            // 
            CheatPlot.Location = new Point(60, 3);
            CheatPlot.Name = "CheatPlot";
            CheatPlot.Size = new Size(27, 25);
            CheatPlot.TabIndex = 4;
            CheatPlot.Text = "P!";
            CheatPlot.UseVisualStyleBackColor = true;
            
            // 
            // Panel3
            // 
            // WinForms Dock layout: Add Fill first, then Bottom, then Top controls in REVERSE visual order
            // Lazarus Panel3: Label2(1), Plots(14), PlotBar(161), Label3(177), Quests(190-alClient), QuestBar(427)
            Panel3.Controls.Clear();
            Panel3.Controls.Add(Quests);   // Fill (alClient) - fills remaining space
            Panel3.Controls.Add(QuestBar); // QuestBar (alBottom)
            Panel3.Controls.Add(Label3);   // Quests label (Top)
            Panel3.Controls.Add(PlotBar);  // PlotBar (Top)
            Panel3.Controls.Add(Plots);    // Plots (Top)
            Panel3.Controls.Add(Label2);   // Plot Development label (Top)
            Panel3.Dock = DockStyle.Right;
            Panel3.Location = new Point(474, 0);
            Panel3.Name = "Panel3";
            Panel3.Size = new Size(200, 444);
            Panel3.TabIndex = 1;
            // No Padding - matches Delphi/Lazarus
            
            // 
            // Label2
            // 
            Label2.Dock = DockStyle.Top;
            Label2.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label2.Location = new Point(1, 1);
            Label2.Name = "Label2";
            Label2.Size = new Size(198, 13);
            Label2.TabIndex = 0;
            Label2.Text = "Plot Development";
            
            // 
            // Plots
            // 
            Plots.Dock = DockStyle.Top;
            Plots.FormattingEnabled = true;
            Plots.Location = new Point(1, 14);
            Plots.Name = "Plots";
            Plots.Size = new Size(198, 147);
            Plots.TabIndex = 1;
            
            // 
            // PlotBar
            // 
            PlotBar.Dock = DockStyle.Top;
            PlotBar.Location = new Point(1, 161);
            PlotBar.Maximum = 0;
            PlotBar.Name = "PlotBar";
            PlotBar.Size = new Size(198, 16);
            PlotBar.TabIndex = 2;
            
            // 
            // Label3
            // 
            Label3.Dock = DockStyle.Top;
            Label3.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label3.Location = new Point(1, 177);
            Label3.Name = "Label3";
            Label3.Size = new Size(198, 13);
            Label3.TabIndex = 3;
            Label3.Text = "Quests";
            
            // 
            // Quests
            // 
            Quests.Dock = DockStyle.Fill;  // Fill remaining space
            Quests.FormattingEnabled = true;
            Quests.Location = new Point(1, 190);
            Quests.Name = "Quests";
            Quests.Size = new Size(198, 237);
            Quests.TabIndex = 4;
            
            // 
            // QuestBar
            // 
            QuestBar.Dock = DockStyle.Bottom;
            QuestBar.Location = new Point(1, 427);
            QuestBar.Maximum = 0;
            QuestBar.Name = "QuestBar";
            QuestBar.Size = new Size(198, 16);
            QuestBar.TabIndex = 5;
            
            // 
            // Panel2
            // 
            // WinForms Dock layout: Add Fill first, then Bottom, then Top controls in REVERSE visual order
            // Lazarus Panel2: Label8(1), Equips(14), InventoryLabel(139), Inventory(152-alClient), Label7(385), EncumBar(401)
            Panel2.Controls.Clear();
            Panel2.Controls.Add(Inventory);  // Fill (alClient) - fills remaining space
            Panel2.Controls.Add(Label7);     // Encumbrance (alBottom)
            Panel2.Controls.Add(EncumBar);   // EncumBar (alBottom)
            Panel2.Controls.Add(InventoryLabelAlsoGameStyle);  // Inventory label (Top)
            Panel2.Controls.Add(Equips);     // Equipment (Top)
            Panel2.Controls.Add(Label8);     // Equipment label (Top)
            Panel2.Dock = DockStyle.Fill;
            Panel2.Location = new Point(200, 0);
            Panel2.Name = "Panel2";
            Panel2.Size = new Size(274, 444);
            Panel2.TabIndex = 2;
            // No Padding - matches Delphi/Lazarus
            
            // 
            // Label8
            // 
            Label8.Dock = DockStyle.Top;
            Label8.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label8.Location = new Point(1, 1);
            Label8.Name = "Label8";
            Label8.Size = new Size(272, 13);
            Label8.TabIndex = 0;
            Label8.Text = "Equipment";
            
            // 
            // Equips
            // 
            Equips.Columns.Add(new ColumnHeader() { Text = "Equipment", Width = 100 });  // 增加列宽让文字显示完整
            Equips.Dock = DockStyle.Top;
            Equips.FullRowSelect = true;
            Equips.HeaderStyle = ColumnHeaderStyle.None;  // Hide header
            Equips.HideSelection = false;
            Equips.Items.AddRange(new ListViewItem[] { new ListViewItem("Weapon"), new ListViewItem("Shield"), new ListViewItem("Helm"), new ListViewItem("Hauberk"), new ListViewItem("Brassarts"), new ListViewItem("Vambraces"), new ListViewItem("Gauntlets"), new ListViewItem("Gambeson"), new ListViewItem("Cuisse"), new ListViewItem("Greaves"), new ListViewItem("Sollerets") });
            Equips.Location = new Point(1, 14);
            Equips.MultiSelect = true;
            Equips.Name = "Equips";
            Equips.ShowItemToolTips = true;
            Equips.Size = new Size(272, 162);
            Equips.TabIndex = 1;
            Equips.UseCompatibleStateImageBehavior = false;
            Equips.View = View.Details;
            
            // 
            // InventoryLabelAlsoGameStyle
            // 
            InventoryLabelAlsoGameStyle.Dock = DockStyle.Top;
            InventoryLabelAlsoGameStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            InventoryLabelAlsoGameStyle.Location = new Point(1, 176);
            InventoryLabelAlsoGameStyle.Name = "InventoryLabelAlsoGameStyle";
            InventoryLabelAlsoGameStyle.Size = new Size(272, 13);
            InventoryLabelAlsoGameStyle.TabIndex = 2;
            InventoryLabelAlsoGameStyle.Text = "Inventory";
            
            // 
            // Inventory
            // 
            Inventory.Columns.AddRange(new ColumnHeader[] { new ColumnHeader() { Text = "Item", Width = 200 }, new ColumnHeader() { Text = "Qty", Width = 69, TextAlign = HorizontalAlignment.Right } });
            Inventory.Dock = DockStyle.Fill;  // Fill remaining space
            Inventory.FullRowSelect = true;
            Inventory.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Inventory.HideSelection = false;
            Inventory.Location = new Point(1, 189);
            Inventory.MultiSelect = true;
            Inventory.Name = "Inventory";
            Inventory.ShowItemToolTips = true;
            Inventory.Size = new Size(272, 225);
            Inventory.TabIndex = 3;
            Inventory.UseCompatibleStateImageBehavior = false;
            Inventory.View = View.Details;
            
            // 
            // Label7
            // 
            Label7.Dock = DockStyle.Bottom;
            Label7.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label7.Location = new Point(1, 414);
            Label7.Name = "Label7";
            Label7.Size = new Size(272, 13);
            Label7.TabIndex = 4;
            Label7.Text = "Encumbrance";
            
            // 
            // EncumBar
            // 
            EncumBar.Dock = DockStyle.Bottom;
            EncumBar.Location = new Point(1, 427);
            EncumBar.Maximum = 100;
            EncumBar.Name = "EncumBar";
            EncumBar.Size = new Size(272, 16);
            EncumBar.TabIndex = 5;
            
            // 
            // vars
            // 
            // vars panel holds small status labels (hidden in normal operation)
            vars.Controls.Add(fTask);
            vars.Controls.Add(fQuest);
            vars.Controls.Add(fQueue);
            vars.Controls.Add(HPStatusLabel);
            vars.Controls.Add(MPStatusLabel);
            vars.Controls.Add(GoldStatusLabel);
            vars.Controls.Add(ExpStatusLabel);
            vars.Location = new Point(188, 24);
            vars.Name = "vars";
            vars.Size = new Size(120, 80);
            vars.TabIndex = 6;
            vars.Visible = false;
            // Note: vars is NOT added to Panel2.Controls - it's a debug overlay only
            
            // 
            // fTask
            // 
            fTask.AutoSize = true;
            fTask.BackColor = Color.LightGreen;
            fTask.Location = new Point(12, 16);
            fTask.Name = "fTask";
            fTask.Size = new Size(27, 13);
            fTask.TabIndex = 0;
            fTask.Text = "fTask";
            
            // 
            // fQuest
            // 
            fQuest.AutoSize = true;
            fQuest.BackColor = Color.LightBlue;
            fQuest.Location = new Point(12, 36);
            fQuest.Name = "fQuest";
            fQuest.Size = new Size(31, 13);
            fQuest.TabIndex = 1;
            fQuest.Text = "fQuest";
            
            // 
            // fQueue
            // 
            fQueue.FormattingEnabled = true;
            fQueue.ItemHeight = 13;
            fQueue.Location = new Point(12, 76);
            fQueue.Name = "fQueue";
            fQueue.Size = new Size(49, 45);
            fQueue.TabIndex = 2;
            
            // 
            // Panel4
            // 
            Panel4.Controls.Add(Kill);
            Panel4.Controls.Add(TaskBar);
            Panel4.Dock = DockStyle.Bottom;
            Panel4.Location = new Point(0, 444);
            Panel4.Name = "Panel4";
            Panel4.Size = new Size(674, 35);
            Panel4.TabIndex = 3;
            
            // 
            // Kill
            // 
            Kill.Location = new Point(1, -1);
            Kill.Name = "Kill";
            Kill.Size = new Size(672, 19);
            Kill.SizingGrip = false;
            Kill.TabIndex = 0;
            Kill.Text = "Welcome to Progress Quest!";
            
            // 
            // TaskBar
            // 
            TaskBar.Dock = DockStyle.Bottom;
            TaskBar.Location = new Point(1, 18);
            TaskBar.Maximum = 100;
            TaskBar.Name = "TaskBar";
            TaskBar.Size = new Size(672, 16);
            TaskBar.TabIndex = 1;
            
            // 
            // Timer1
            // 
            Timer1.Enabled = false;
            Timer1.Interval = 100;
            
            // 
            // ImageList1
            // 
            ImageList1.ColorDepth = ColorDepth.Depth8Bit;
            ImageList1.ImageSize = new Size(12, 12);
            ImageList1.TransparentColor = Color.Transparent;
            ResumeLayout(false);
        }

        #endregion

        private Panel Panel1;
        private Label Label1;
        private ListView Traits;
        private ListView Stats;
        private Label Label6;
        private ProgressBar ExpBar;
        private Label Label4;
        private ListView Spells;
        private Panel Cheats;
        private Button CashIn;
        private Button Button1;
        private Button FinishQuest;
        private Button Button3;
        private Button CheatPlot;
        private Panel Panel3;
        private Label Label2;
        private CheckedListBox Plots;
        private ProgressBar PlotBar;
        private Label Label3;
        private CheckedListBox Quests;
        private ProgressBar QuestBar;
        private Panel Panel2;
        private Label Label8;
        private ListView Equips;
        private Label InventoryLabelAlsoGameStyle;
        private ListView Inventory;
        private Label Label7;
        private ProgressBar EncumBar;
        private Panel vars;
        private Label fTask;
        private Label fQuest;
        private ListBox fQueue;
        private Panel Panel4;
        private StatusStrip Kill;
        private ProgressBar TaskBar;
        private System.Windows.Forms.Timer Timer1;
        private ImageList ImageList1;
        private Label HPStatusLabel;
        private Label MPStatusLabel;
        private Label GoldStatusLabel;
        private Label ExpStatusLabel;
    }
}