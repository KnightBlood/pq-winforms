namespace progressquest.Forms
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
            TraitColumn = new ColumnHeader();
            TraitValueColumn = new ColumnHeader();
            StatColumn = new ColumnHeader();
            StatValueColumn = new ColumnHeader();
            SpellColumn = new ColumnHeader();
            LevelColumn = new ColumnHeader();
            PositionColumn = new ColumnHeader();
            EquippedColumn = new ColumnHeader();
            ItemColumn = new ColumnHeader();
            QtyColumn = new ColumnHeader();
            PlotColumn = new ColumnHeader();
            ProgressColumn = new ColumnHeader();
            QuestColumn = new ColumnHeader();
            StatusColumn = new ColumnHeader();
            Panel1 = new Panel();
            Spells = new ListView();
            Label4 = new Label();
            ExpBar = new ProgressBar();
            Label6 = new Label();
            Stats = new ListView();
            Traits = new ListView();
            Label1 = new Label();
            Panel2 = new Panel();
            Label7 = new Label();
            EncumBar = new ProgressBar();
            Inventory = new ListView();
            InventoryLabelAlsoGameStyle = new Label();
            Equips = new ListView();
            Label8 = new Label();
            Panel3 = new Panel();
            QuestBar = new ProgressBar();
            Quests = new ListView();
            Label3 = new Label();
            PlotBar = new ProgressBar();
            Plots = new ListView();
            Label2 = new Label();
            Panel4 = new Panel();
            TaskBar = new ProgressBar();
            Status = new Label();
            Panel1.SuspendLayout();
            Panel2.SuspendLayout();
            Panel3.SuspendLayout();
            Panel4.SuspendLayout();
            SuspendLayout();
            // 
            // TraitColumn
            // 
            TraitColumn.Text = "Trait";
            TraitColumn.Width = 150;
            // 
            // TraitValueColumn
            // 
            TraitValueColumn.Text = "Value";
            TraitValueColumn.Width = 100;
            // 
            // StatColumn
            // 
            StatColumn.Text = "Stat";
            StatColumn.Width = 150;
            // 
            // StatValueColumn
            // 
            StatValueColumn.Text = "Value";
            StatValueColumn.Width = 100;
            // 
            // SpellColumn
            // 
            SpellColumn.Text = "Spell";
            SpellColumn.Width = 200;
            // 
            // LevelColumn
            // 
            LevelColumn.Text = "Level";
            LevelColumn.Width = 50;
            // 
            // PositionColumn
            // 
            PositionColumn.Text = "Position";
            PositionColumn.Width = 150;
            // 
            // EquippedColumn
            // 
            EquippedColumn.Text = "Equipped";
            EquippedColumn.Width = 200;
            // 
            // ItemColumn
            // 
            ItemColumn.Text = "Item";
            ItemColumn.Width = 250;
            // 
            // QtyColumn
            // 
            QtyColumn.Text = "Qty";
            QtyColumn.Width = 100;
            // 
            // PlotColumn
            // 
            PlotColumn.Text = "Plot";
            PlotColumn.Width = 200;
            // 
            // ProgressColumn
            // 
            ProgressColumn.Text = "Progress";
            ProgressColumn.Width = 50;
            // 
            // QuestColumn
            // 
            QuestColumn.Text = "Quest";
            QuestColumn.Width = 200;
            // 
            // StatusColumn
            // 
            StatusColumn.Text = "Status";
            StatusColumn.Width = 50;
            // 
            // Panel1
            // 
            Panel1.Controls.Add(Spells);
            Panel1.Controls.Add(Label4);
            Panel1.Controls.Add(ExpBar);
            Panel1.Controls.Add(Label6);
            Panel1.Controls.Add(Stats);
            Panel1.Controls.Add(Traits);
            Panel1.Controls.Add(Label1);
            Panel1.Dock = DockStyle.Left;
            Panel1.Location = new Point(0, 0);
            Panel1.Margin = new Padding(4, 5, 4, 5);
            Panel1.Name = "Panel1";
            Panel1.Size = new Size(300, 735);
            Panel1.TabIndex = 0;
            // 
            // Spells
            // 
            Spells.Columns.AddRange(new ColumnHeader[] { SpellColumn, LevelColumn });
            Spells.Dock = DockStyle.Fill;
            Spells.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Spells.FullRowSelect = true;
            Spells.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Spells.Location = new Point(0, 270);
            Spells.Margin = new Padding(4, 5, 4, 5);
            Spells.MultiSelect = false;
            Spells.Name = "Spells";
            Spells.Size = new Size(300, 465);
            Spells.TabIndex = 6;
            Spells.UseCompatibleStateImageBehavior = false;
            Spells.View = View.Details;
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.Dock = DockStyle.Top;
            Label4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label4.Location = new Point(0, 253);
            Label4.Margin = new Padding(4, 0, 4, 0);
            Label4.Name = "Label4";
            Label4.Size = new Size(85, 17);
            Label4.TabIndex = 5;
            Label4.Text = "Spell Book";
            // 
            // ExpBar
            // 
            ExpBar.Dock = DockStyle.Top;
            ExpBar.Location = new Point(0, 228);
            ExpBar.Margin = new Padding(4, 5, 4, 5);
            ExpBar.Name = "ExpBar";
            ExpBar.Size = new Size(300, 25);
            ExpBar.Step = 1;
            ExpBar.TabIndex = 4;
            // 
            // Label6
            // 
            Label6.AutoSize = true;
            Label6.Dock = DockStyle.Top;
            Label6.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label6.Location = new Point(0, 211);
            Label6.Margin = new Padding(4, 0, 4, 0);
            Label6.Name = "Label6";
            Label6.Size = new Size(78, 17);
            Label6.TabIndex = 3;
            Label6.Text = "Experience";
            // 
            // Stats
            // 
            Stats.Columns.AddRange(new ColumnHeader[] { StatColumn, StatValueColumn });
            Stats.Dock = DockStyle.Top;
            Stats.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Stats.FullRowSelect = true;
            Stats.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Stats.Location = new Point(0, 114);
            Stats.Margin = new Padding(4, 5, 4, 5);
            Stats.MultiSelect = false;
            Stats.Name = "Stats";
            Stats.Size = new Size(300, 97);
            Stats.TabIndex = 2;
            Stats.UseCompatibleStateImageBehavior = false;
            Stats.View = View.Details;
            // 
            // Traits
            // 
            Traits.Columns.AddRange(new ColumnHeader[] { TraitColumn, TraitValueColumn });
            Traits.Dock = DockStyle.Top;
            Traits.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Traits.FullRowSelect = true;
            Traits.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Traits.Location = new Point(0, 17);
            Traits.Margin = new Padding(4, 5, 4, 5);
            Traits.MultiSelect = false;
            Traits.Name = "Traits";
            Traits.Size = new Size(300, 97);
            Traits.TabIndex = 1;
            Traits.UseCompatibleStateImageBehavior = false;
            Traits.View = View.Details;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Dock = DockStyle.Top;
            Label1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label1.Location = new Point(0, 0);
            Label1.Margin = new Padding(4, 0, 4, 0);
            Label1.Name = "Label1";
            Label1.Size = new Size(126, 17);
            Label1.TabIndex = 0;
            Label1.Text = "Character Sheet";
            // 
            // Panel2
            // 
            Panel2.Controls.Add(Label7);
            Panel2.Controls.Add(EncumBar);
            Panel2.Controls.Add(Inventory);
            Panel2.Controls.Add(InventoryLabelAlsoGameStyle);
            Panel2.Controls.Add(Equips);
            Panel2.Controls.Add(Label8);
            Panel2.Location = new Point(300, 0);
            Panel2.Margin = new Padding(4, 5, 4, 5);
            Panel2.Name = "Panel2";
            Panel2.Size = new Size(422, 735);
            Panel2.TabIndex = 1;
            // 
            // Label7
            // 
            Label7.AutoSize = true;
            Label7.Dock = DockStyle.Bottom;
            Label7.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label7.Location = new Point(0, 693);
            Label7.Margin = new Padding(4, 0, 4, 0);
            Label7.Name = "Label7";
            Label7.Size = new Size(95, 17);
            Label7.TabIndex = 4;
            Label7.Text = "Encumbrance";
            // 
            // EncumBar
            // 
            EncumBar.Dock = DockStyle.Bottom;
            EncumBar.Location = new Point(0, 710);
            EncumBar.Margin = new Padding(4, 5, 4, 5);
            EncumBar.Name = "EncumBar";
            EncumBar.Size = new Size(422, 25);
            EncumBar.Step = 1;
            EncumBar.TabIndex = 5;
            // 
            // Inventory
            // 
            Inventory.Columns.AddRange(new ColumnHeader[] { ItemColumn, QtyColumn });
            Inventory.Dock = DockStyle.Fill;
            Inventory.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Inventory.FullRowSelect = true;
            Inventory.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Inventory.Location = new Point(0, 281);
            Inventory.Margin = new Padding(4, 5, 4, 5);
            Inventory.MultiSelect = false;
            Inventory.Name = "Inventory";
            Inventory.Size = new Size(422, 454);
            Inventory.TabIndex = 3;
            Inventory.UseCompatibleStateImageBehavior = false;
            Inventory.View = View.Details;
            // 
            // InventoryLabelAlsoGameStyle
            // 
            InventoryLabelAlsoGameStyle.AutoSize = true;
            InventoryLabelAlsoGameStyle.Dock = DockStyle.Top;
            InventoryLabelAlsoGameStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            InventoryLabelAlsoGameStyle.Location = new Point(0, 264);
            InventoryLabelAlsoGameStyle.Margin = new Padding(4, 0, 4, 0);
            InventoryLabelAlsoGameStyle.Name = "InventoryLabelAlsoGameStyle";
            InventoryLabelAlsoGameStyle.Size = new Size(75, 17);
            InventoryLabelAlsoGameStyle.TabIndex = 2;
            InventoryLabelAlsoGameStyle.Text = "Inventory";
            // 
            // Equips
            // 
            Equips.Columns.AddRange(new ColumnHeader[] { PositionColumn, EquippedColumn });
            Equips.Dock = DockStyle.Top;
            Equips.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Equips.FullRowSelect = true;
            Equips.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Equips.Location = new Point(0, 17);
            Equips.Margin = new Padding(4, 5, 4, 5);
            Equips.MultiSelect = false;
            Equips.Name = "Equips";
            Equips.Size = new Size(422, 247);
            Equips.TabIndex = 1;
            Equips.UseCompatibleStateImageBehavior = false;
            Equips.View = View.Details;
            // 
            // Label8
            // 
            Label8.AutoSize = true;
            Label8.Dock = DockStyle.Top;
            Label8.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label8.Location = new Point(0, 0);
            Label8.Margin = new Padding(4, 0, 4, 0);
            Label8.Name = "Label8";
            Label8.Size = new Size(84, 17);
            Label8.TabIndex = 0;
            Label8.Text = "Equipment";
            // 
            // Panel3
            // 
            Panel3.Controls.Add(QuestBar);
            Panel3.Controls.Add(Quests);
            Panel3.Controls.Add(Label3);
            Panel3.Controls.Add(PlotBar);
            Panel3.Controls.Add(Plots);
            Panel3.Controls.Add(Label2);
            Panel3.Dock = DockStyle.Right;
            Panel3.Location = new Point(723, 0);
            Panel3.Margin = new Padding(4, 5, 4, 5);
            Panel3.Name = "Panel3";
            Panel3.Size = new Size(300, 735);
            Panel3.TabIndex = 2;
            // 
            // QuestBar
            // 
            QuestBar.Dock = DockStyle.Bottom;
            QuestBar.Location = new Point(0, 710);
            QuestBar.Margin = new Padding(4, 5, 4, 5);
            QuestBar.Name = "QuestBar";
            QuestBar.Size = new Size(300, 25);
            QuestBar.Step = 1;
            QuestBar.TabIndex = 5;
            // 
            // Quests
            // 
            Quests.Columns.AddRange(new ColumnHeader[] { QuestColumn, StatusColumn });
            Quests.Dock = DockStyle.Fill;
            Quests.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Quests.FullRowSelect = true;
            Quests.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Quests.Location = new Point(0, 283);
            Quests.Margin = new Padding(4, 5, 4, 5);
            Quests.MultiSelect = false;
            Quests.Name = "Quests";
            Quests.Size = new Size(300, 452);
            Quests.TabIndex = 4;
            Quests.UseCompatibleStateImageBehavior = false;
            Quests.View = View.Details;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Dock = DockStyle.Top;
            Label3.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label3.Location = new Point(0, 266);
            Label3.Margin = new Padding(4, 0, 4, 0);
            Label3.Name = "Label3";
            Label3.Size = new Size(59, 17);
            Label3.TabIndex = 3;
            Label3.Text = "Quests";
            // 
            // PlotBar
            // 
            PlotBar.Dock = DockStyle.Top;
            PlotBar.Location = new Point(0, 241);
            PlotBar.Margin = new Padding(4, 5, 4, 5);
            PlotBar.Maximum = 26;
            PlotBar.Name = "PlotBar";
            PlotBar.Size = new Size(300, 25);
            PlotBar.Step = 1;
            PlotBar.TabIndex = 2;
            // 
            // Plots
            // 
            Plots.Columns.AddRange(new ColumnHeader[] { PlotColumn, ProgressColumn });
            Plots.Dock = DockStyle.Top;
            Plots.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Plots.FullRowSelect = true;
            Plots.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Plots.Location = new Point(0, 17);
            Plots.Margin = new Padding(4, 5, 4, 5);
            Plots.MultiSelect = false;
            Plots.Name = "Plots";
            Plots.Size = new Size(300, 224);
            Plots.TabIndex = 1;
            Plots.UseCompatibleStateImageBehavior = false;
            Plots.View = View.Details;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Dock = DockStyle.Top;
            Label2.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label2.Location = new Point(0, 0);
            Label2.Margin = new Padding(4, 0, 4, 0);
            Label2.Name = "Label2";
            Label2.Size = new Size(135, 17);
            Label2.TabIndex = 0;
            Label2.Text = "Plot Development";
            // 
            // Panel4
            // 
            Panel4.Controls.Add(TaskBar);
            Panel4.Controls.Add(Status);
            Panel4.Dock = DockStyle.Bottom;
            Panel4.Location = new Point(0, 735);
            Panel4.Margin = new Padding(4, 5, 4, 5);
            Panel4.Name = "Panel4";
            Panel4.Size = new Size(1023, 54);
            Panel4.TabIndex = 3;
            // 
            // TaskBar
            // 
            TaskBar.Dock = DockStyle.Bottom;
            TaskBar.Location = new Point(0, 29);
            TaskBar.Margin = new Padding(4, 5, 4, 5);
            TaskBar.Name = "TaskBar";
            TaskBar.Size = new Size(1023, 25);
            TaskBar.Step = 1;
            TaskBar.TabIndex = 1;
            // 
            // Status
            // 
            Status.Dock = DockStyle.Top;
            Status.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Status.Location = new Point(0, 0);
            Status.Margin = new Padding(4, 0, 4, 0);
            Status.Name = "Status";
            Status.Size = new Size(1023, 29);
            Status.TabIndex = 0;
            Status.Text = "Welcome to Progress Quest!";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1023, 789);
            Controls.Add(Panel1);
            Controls.Add(Panel2);
            Controls.Add(Panel3);
            Controls.Add(Panel4);
            Margin = new Padding(4, 5, 4, 5);
            Name = "MainForm";
            Text = "Progress Quest";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            Panel1.ResumeLayout(false);
            Panel1.PerformLayout();
            Panel2.ResumeLayout(false);
            Panel2.PerformLayout();
            Panel3.ResumeLayout(false);
            Panel3.PerformLayout();
            Panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel Panel1;
        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.ListView Traits;
        private System.Windows.Forms.ColumnHeader TraitColumn;
        private System.Windows.Forms.ColumnHeader TraitValueColumn;
        private System.Windows.Forms.Label Label6;
        private System.Windows.Forms.ProgressBar ExpBar;
        private System.Windows.Forms.Label Label4;
        private System.Windows.Forms.ListView Stats;
        private System.Windows.Forms.ColumnHeader StatColumn;
        private System.Windows.Forms.ColumnHeader StatValueColumn;
        private System.Windows.Forms.ListView Spells;
        private System.Windows.Forms.ColumnHeader SpellColumn;
        private System.Windows.Forms.ColumnHeader LevelColumn;
        private System.Windows.Forms.Panel Panel2;
        private System.Windows.Forms.Label InventoryLabelAlsoGameStyle;
        private System.Windows.Forms.Label Label7;
        private System.Windows.Forms.Label Label8;
        private System.Windows.Forms.ListView Equips;
        private System.Windows.Forms.ColumnHeader PositionColumn;
        private System.Windows.Forms.ColumnHeader EquippedColumn;
        private System.Windows.Forms.ListView Inventory;
        private System.Windows.Forms.ColumnHeader ItemColumn;
        private System.Windows.Forms.ColumnHeader QtyColumn;
        private System.Windows.Forms.ProgressBar EncumBar;
        private System.Windows.Forms.Panel Panel3;
        private System.Windows.Forms.Label Label3;
        private System.Windows.Forms.Label Label2;
        private System.Windows.Forms.ListView Plots;
        private System.Windows.Forms.ColumnHeader PlotColumn;
        private System.Windows.Forms.ColumnHeader ProgressColumn;
        private System.Windows.Forms.ProgressBar PlotBar;
        private System.Windows.Forms.ListView Quests;
        private System.Windows.Forms.ColumnHeader QuestColumn;
        private System.Windows.Forms.ColumnHeader StatusColumn;
        private System.Windows.Forms.ProgressBar QuestBar;
        private System.Windows.Forms.Panel Panel4;
        private System.Windows.Forms.Label Status;
        private System.Windows.Forms.ProgressBar TaskBar;
    }
}
