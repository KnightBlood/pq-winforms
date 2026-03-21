using System;
using System.Windows.Forms;
using progressquest.Models;
using progressquest.IO;
using progressquest.Core;

namespace progressquest.Forms
{
    /// <summary>
    /// 主游戏窗体
    /// 移植自 Delphi Main.pas
    /// </summary>
    public partial class MainForm : Form
    {
        private GameState gameState;
        private GameEngine engine;
        private SaveManager saveManager;
        private System.Windows.Forms.Timer gameTimer;
        private DateTime lastTickTime; // 记录上次 Tick 的时间

        public MainForm()
        {
            InitializeComponent();
            InitializeGame();
            
            // 设置 Timer 间隔为 100ms，与 Delphi 原版一致
            gameTimer.Interval = 100;
            gameTimer.Tick += GameTimer_Tick;
        }

        private void InitializeGame()
        {
            gameState = new GameState();
            engine = new GameEngine(gameState);
            saveManager = new SaveManager();
            
            gameTimer = new System.Windows.Forms.Timer();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // 计算经过的时间（毫秒）
            var currentTime = DateTime.Now;
            int elapsed = (int)(currentTime - lastTickTime).TotalMilliseconds;
            
            // 限制最大 elapsed 值，避免卡顿后进度条飞跳
            if (elapsed > 100) elapsed = 100;
            if (elapsed < 0) elapsed = 0;
            
            lastTickTime = currentTime;
            
            GameLoop(elapsed);
        }

        private void GameLoop(int elapsed)
        {
            if (gameState.TaskPos > 0)
            {
                // 使用实际经过的时间来减少 TaskPos
                gameState.TaskPos -= elapsed;
                if (gameState.TaskPos < 0) gameState.TaskPos = 0;
                
                UpdateTaskBar();
            }
            else
            {
                // 任务完成时推进其他进度条
                CompleteCurrentTask();
            }
        }

        private void CompleteCurrentTask()
        {
            // Simplified task completion for WinForms
            if (gameState.TaskPos <= 0)
            {
                PerformKillTask();
            }
        }

        private void PerformKillTask()
        {
            // 获得经验值（任务完成时一次性获得）
            int expGain = gameState.TaskMax / 1000;
            gameState.ExpPos += expGain;
            
            // 检查是否升级
            if (gameState.ExpPos >= gameState.ExpMax)
            {
                LevelUp();
            }
            
            // 增加任务进度（只有在有 plot 的情况下）
            if (gameState.Plots.Count > 1)
            {
                int questProgress = gameState.TaskMax / 1000;
                if (gameState.QuestPos < gameState.QuestMax)
                {
                    gameState.QuestPos += questProgress;
                }
            }
            
            // 增加剧情进度
            if (gameState.PlotPos < gameState.PlotMax && gameState.TaskCaption != "load")
            {
                int plotProgress = gameState.TaskMax / 1000;
                gameState.PlotPos += plotProgress;
            }
            
            // 重置任务
            gameState.TaskPos = gameState.TaskMax;
            UpdateUI();
        }

        private void PerformQuestTask()
        {
            gameState.QuestPos++;
            
            if (gameState.QuestPos >= gameState.QuestMax)
            {
                CompleteQuest();
            }
            
            gameState.TaskPos = gameState.TaskMax;
            UpdateUI();
        }

        private void CompleteQuest()
        {
            engine.CompleteQuest();
            gameState.ResetQuest();
            gameState.TaskPos = gameState.TaskMax;
        }

        private void LevelUp()
        {
            engine.LevelUp();
            Status.Text = $"Level Up! You are now level {gameState.Level}";
        }

        private int LevelUpTime(int level)
        {
            // ~20 minutes for level 1, eventually dominated by exponential
            return (int)Math.Round((20.0 + Math.Pow(1.15, level)) * 60.0);
        }

        private void DequeueNextTask()
        {
            // Task is already set by CompleteCurrentTask
            DisplayTask("");
        }

        private void DisplayTask(string task)
        {
            gameState.TaskPos = gameState.TaskMax;
            TaskBar.Value = 0;
            TaskBar.Maximum = (int)gameState.TaskMax;
            
            Status.Text = "You are searching for a monster to slay...";
        }

        private void UpdateUI()
        {
            UpdateTraits();
            UpdateStats();
            UpdateSpells();
            UpdateEquips();
            UpdateInventory();
            UpdateQuests();
            UpdatePlots();
            UpdateBars();
        }

        private void UpdateTraits()
        {
            Traits.BeginUpdate();
            try
            {
                Traits.Items.Clear();
                
                var nameItem = new ListViewItem("Name");
                nameItem.SubItems.Add(gameState.traitName);
                Traits.Items.Add(nameItem);
                
                var raceItem = new ListViewItem("Race");
                raceItem.SubItems.Add(gameState.traitRace);
                Traits.Items.Add(raceItem);
                
                var classItem = new ListViewItem("Class");
                classItem.SubItems.Add(gameState.traitKlass);
                Traits.Items.Add(classItem);
                
                var levelItem = new ListViewItem("Level");
                levelItem.SubItems.Add(gameState.Level.ToString());
                Traits.Items.Add(levelItem);
            }
            finally
            {
                Traits.EndUpdate();
            }
        }

        private void UpdateStats()
        {
            Stats.BeginUpdate();
            try
            {
                Stats.Items.Clear();
                foreach (var stat in gameState.Stats)
                {
                    var item = new ListViewItem(stat.Key);
                    item.SubItems.Add(stat.Value.ToString());
                    Stats.Items.Add(item);
                }
            }
            finally
            {
                Stats.EndUpdate();
            }
        }

        private void UpdateSpells()
        {
            Spells.BeginUpdate();
            try
            {
                Spells.Items.Clear();
                foreach (var spell in gameState.Spells)
                {
                    var item = new ListViewItem(spell.Name);
                    item.SubItems.Add(spell.Level.ToString());
                    Spells.Items.Add(item);
                }
            }
            finally
            {
                Spells.EndUpdate();
            }
        }

        private void UpdateEquips()
        {
            Equips.BeginUpdate();
            try
            {
                Equips.Items.Clear();
                foreach (var equip in gameState.Equips)
                {
                    var item = new ListViewItem(equip.Slot);
                    item.SubItems.Add(equip.Item);
                    Equips.Items.Add(item);
                }
            }
            finally
            {
                Equips.EndUpdate();
            }
        }

        private void UpdateInventory()
        {
            Inventory.BeginUpdate();
            try
            {
                Inventory.Items.Clear();
                foreach (var item in gameState.Inventory)
                {
                    var listItem = new ListViewItem(item.Name);
                    listItem.SubItems.Add(item.Quantity.ToString());
                    Inventory.Items.Add(listItem);
                }
            }
            finally
            {
                Inventory.EndUpdate();
            }
        }

        private void UpdateQuests()
        {
            Quests.BeginUpdate();
            try
            {
                Quests.Items.Clear();
                foreach (var quest in gameState.Quests)
                {
                    var item = new ListViewItem(quest.Name);
                    item.SubItems.Add(quest.Completed ? "Done" : "Active");
                    Quests.Items.Add(item);
                }
            }
            finally
            {
                Quests.EndUpdate();
            }
        }

        private void UpdatePlots()
        {
            Plots.BeginUpdate();
            try
            {
                Plots.Items.Clear();
                foreach (var plot in gameState.Plots)
                {
                    var item = new ListViewItem(plot.Name);
                    item.SubItems.Add(plot.Completed ? "Done" : "Active");
                    Plots.Items.Add(item);
                }
            }
            finally
            {
                Plots.EndUpdate();
            }
        }

        private void UpdateBars()
        {
            // 先设置 Maximum，再设置 Value，避免 Value 超过 Maximum
            ExpBar.Maximum = (int)gameState.ExpMax;
            ExpBar.Value = (int)Math.Min(gameState.ExpPos, gameState.ExpMax);
            
            QuestBar.Maximum = (int)gameState.QuestMax;
            QuestBar.Value = (int)Math.Min(gameState.QuestPos, gameState.QuestMax);
            
            PlotBar.Maximum = (int)gameState.PlotMax;
            PlotBar.Value = (int)Math.Min(gameState.PlotPos, gameState.PlotMax);
            
            UpdateEncumbrance();
        }

        private void UpdateEncumbrance()
        {
            int encumbrance = gameState.GetEncumbrance();
            EncumBar.Value = Math.Min(encumbrance, EncumBar.Maximum);
        }

        private void UpdateTaskBar()
        {
            // 先设置 Maximum，再设置 Value
            TaskBar.Maximum = (int)gameState.TaskMax;
            TaskBar.Value = (int)Math.Min(gameState.TaskMax - gameState.TaskPos, gameState.TaskMax);
        }

        public void LoadGame(string filename)
        {
            try
            {
                gameState = saveManager.Load(filename);
                engine = new GameEngine(gameState);
                
                // 检查是否需要初始化任务（新游戏或存档没有任务队列）
                if (gameState.TaskQueue.Count == 0)
                {
                    // 模拟原版 GoButtonClick 逻辑
                    // 先设置当前任务
                    engine.Task("Loading", 2000);
                    
                    // 再添加后续任务到队列
                    engine.Q("task|10|Experiencing an enigmatic and foreboding night vision");
                    engine.Q("task|6|Much is revealed about that wise old bastard you'd underestimated");
                    engine.Q("task|6|A shocking series of events leaves you alone and bewildered, but resolute");
                    engine.Q("task|4|Drawing upon an unexpected reserve of determination, you set out on a long and dangerous journey");
                    engine.Q("plot|2|Loading");
                    
                    // 初始化剧情
                    gameState.Plots.Clear();
                    gameState.Plots.Add(new PlotEntry { Name = "Prologue", Completed = false });
                    gameState.PlotMax = 26;
                }
                
                UpdateUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading game: {ex.Message}");
            }
        }

        public void SetCharacterData(NewCharacterForm newCharForm)
        {
            // 设置角色基本信息
            gameState.Name = newCharForm.CharacterName;
            gameState.Race = newCharForm.CharacterRace;
            gameState.Class = newCharForm.CharacterKlass;
            
            // 设置属性值
            foreach (var stat in newCharForm.CharacterStats)
            {
                gameState.Stats[stat.Key] = stat.Value;
            }
            
            // 初始化所有装备槽位
            gameState.Equips.Clear();
            foreach (var slot in GameData.EquipSlots)
            {
                var item = slot == "Weapon" ? "Sharp Stick" : "";
                gameState.Equips.Add(new EquipEntry { Slot = slot, Item = item });
            }
            
            // 初始化背包
            gameState.Inventory.Clear();
            gameState.Inventory.Add(new InventoryEntry { Name = "Gold", Quantity = 0 });
            
            // 初始化经验值
            gameState.ExpPos = 0;
            gameState.ExpMax = LevelUpTime(1);
            
            // 初始化游戏状态
            engine = new GameEngine(gameState);
            
            // 模拟原版 GoButtonClick 逻辑
            // 先设置当前任务
            engine.Task("Loading", 2000);
            
            // 再添加后续任务到队列
            engine.Q("task|10|Experiencing an enigmatic and foreboding night vision");
            engine.Q("task|6|Much is revealed about that wise old bastard you'd underestimated");
            engine.Q("task|6|A shocking series of events leaves you alone and bewildered, but resolute");
            engine.Q("task|4|Drawing upon an unexpected reserve of determination, you set out on a long and dangerous journey");
            engine.Q("plot|2|Loading");
            
            // 初始化剧情
            gameState.Plots.Clear();
            gameState.Plots.Add(new PlotEntry { Name = "Prologue", Completed = false });
            gameState.PlotMax = 26;
            
            UpdateUI();
        }

        private void SaveGame()
        {
            try
            {
                string filename = $"{gameState.traitName}.pq";
                saveManager.Save(gameState, filename);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving game: {ex.Message}");
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveGame();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 初始化计时器
            lastTickTime = DateTime.Now;
            
            // 启动第一个任务
            engine.Dequeue();
            
            // 启动游戏循环
            gameTimer.Enabled = true;
            
            UpdateUI();
        }
    }
}
