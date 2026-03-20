using System.Linq;
using System.Text;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Runtime.Serialization.Formatters.Binary; // 添加序列化支持
using Microsoft.VisualBasic;

namespace progressquest
{
    public partial class MainForm : Form
    {
        // 游戏状态变量
        private ulong FLastTick;
        private bool FReportSave = false;
        private bool FMakeBackups = false;
        private bool FMinToTray = true;
        private string? FSaveFileName = "";

        // 角色与 UI 绑定
        private CharacterData? FCharacter;
        private bool FNeedsUiRefresh = false;

#pragma warning disable CS0414 // 字段“MainForm.FUpdatingHistoryLists”已被赋值，但从未使用过它的值
        private bool FUpdatingHistoryLists = false;
#pragma warning disable CS0414 // 字段“MainForm.FCurrentTask”已被赋值，但从未使用过它的值
        private string FCurrentTask = "";
#pragma warning restore CS0414
        private string FCurrentQuest = "";
        private int FTaskProgress = 0;
        private int FQuestProgress = 0;
        private int FPlotProgress = 0;
        private int FExp = 0;
        private int FLevel = 1;
        private int FGold = 0;
#pragma warning disable CS0414 // Field is assigned but never used
        private bool FIsWorking = false;
#pragma warning restore CS0414
        private Random random = new Random();
        private NotifyIcon? FTrayIcon;
        private ContextMenuStrip? trayMenu;

        // 额外状态
#pragma warning disable CS0414 // Field is assigned but never used
        private bool FLogEvents = false;           // 是否记录日志 (未启用)
#pragma warning restore CS0414
        private bool FExportSheets = false;        // 是否导出角色统计
        private int FHistoryClickIndex = -1;
        private bool FHistoryClickChecked = false;
        private CheckedListBox? FHistoryClickList;
        private ToolStripStatusLabel? FStatusLabel;
        private CheatsForm? FCheats;  // 作弊窗体
        private string FMotto = "";  // 座右铭
        private string FGuild = "";  // 公会
        private int FPasskey = 0;  // 在线模式 Passkey
        private string FHostName = "";  // 服务器名称
        private string FHostAddr = "";  // 服务器地址
        private string FLogin = "";  // 登录账号
        private string FPassword = "";  // 登录密码

        // 存档相关常量
        private const string kFileExt = ".pq";
        private const string kSaveSignature = "PQLAZ1";
        private const int kSaveVersion = 2;

        public MainForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        public MainForm(CharacterData? character)
            : this()
        {
            if (character != null)
            {
                StartNewGame(character);
            }
        }

        private void InitializeCustomComponents()
        {
            // 设置进度条范围
            ExpBar.Maximum = 100;
            TaskBar.Maximum = 100;
            EncumBar.Maximum = 100;
            QuestBar.Maximum = 100;
            PlotBar.Maximum = 100;

            // 使用原始 pq.ico 作为程序图标（如果存在）
            try
            {
                string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pq.ico");
                if (File.Exists(iconPath))
                {
                    this.Icon = new Icon(iconPath);
                }
            }
            catch
            {
                // 忽略图标加载错误
            }

            // 初始化状态文本
            fTask.Text = "fTask";
            fQuest.Text = "fQuest";
            Kill.Text = "Welcome to Progress Quest!";

            // 绑定事件
            Timer1.Tick += Timer1_Tick;
            CashIn.Click += CashIn_Click;
            Button1.Click += Button1_Click;
            FinishQuest.Click += FinishQuest_Click;
            CheatPlot.Click += CheatPlot_Click;
            Button3.Click += Button3_Click; // SpeedButton1Click equivalent
            
            // 启用 KeyDown 事件处理
            this.KeyDown += MainForm_KeyDown;

            // 历史列表的勾选/点击行为模仿原始Lazarus版本
            Plots.MouseDown += HistoryList_MouseDown;
            Quests.MouseDown += HistoryList_MouseDown;
            Plots.ItemCheck += HistoryList_ItemCheck;
            Quests.ItemCheck += HistoryList_ItemCheck;

            // 初始化游戏
            InitializeGame();

            // 启动计时器
            FLastTick = (ulong)Environment.TickCount64;
        }

        private void SetupTrayIcon()
        {
            FTrayIcon = new NotifyIcon()
            {
                Icon = this.Icon ?? SystemIcons.Application,
                Text = "Progress Quest",
                Visible = false
            };
            
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("Restore", null, (s, e) => RestoreIt());
            trayMenu.Items.Add("Exit", null, (s, e) => Application.Exit());
            
            FTrayIcon.ContextMenuStrip = trayMenu;
            FTrayIcon.MouseClick += (s, e) => 
            {
                if (e.Button == MouseButtons.Left)
                {
                    RestoreIt();
                }
            };
        }

        private void SetStatus(string text)
        {
            if (FStatusLabel == null)
            {
                FStatusLabel = new ToolStripStatusLabel();
                Kill.Items.Clear();
                Kill.Items.Add(FStatusLabel);
            }
            FStatusLabel.Text = text;
        }

        private void HistoryList_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (sender is CheckedListBox list)
            {
                int index = list.IndexFromPoint(e.Location);
                if (index >= 0 && index < list.Items.Count)
                {
                    FHistoryClickList = list;
                    FHistoryClickIndex = index;
                    FHistoryClickChecked = list.GetItemChecked(index);
                }
                else
                {
                    FHistoryClickList = null;
                    FHistoryClickIndex = -1;
                }
            }
        }

        private void HistoryList_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (FUpdatingHistoryLists) return;
            if (!(sender is CheckedListBox list)) return;

            int index = (list == FHistoryClickList) ? FHistoryClickIndex : e.Index;
            if (index < 0 || index >= list.Items.Count) return;

            bool wasChecked;
            if (list == FHistoryClickList && index == FHistoryClickIndex)
                wasChecked = FHistoryClickChecked;
            else
                wasChecked = !list.GetItemChecked(index);

            FUpdatingHistoryLists = true;
            try
            {
                e.NewValue = wasChecked ? CheckState.Checked : CheckState.Unchecked;
            }
            finally
            {
                FUpdatingHistoryLists = false;
                FHistoryClickList = null;
                FHistoryClickIndex = -1;
            }
        }

        private void InitializeGame()
        {
            // 这里不再自动填充示例数据。具体游戏初始化由 StartNewGame / LoadGame 负责。
            ClearAllSelections();
        }

        private void Timer1_Tick(object? sender, EventArgs e)
        {
            // 获取当前时间刻度
            ulong currentTick = (ulong)Environment.TickCount64;
            ulong elapsed = currentTick - FLastTick;
            FLastTick = currentTick;

            // 更新游戏逻辑
            UpdateGameLogic(elapsed);

            // 更新界面
            UpdateUI();
        }

        private void UpdateGameLogic(ulong elapsed)
        {
            // Timer tick is in milliseconds; the game uses 100ms "ticks" for progress units.
            int interval = Math.Max(1, Timer1.Interval);
            int ticks = (int)(elapsed / (ulong)interval);
            if (ticks < 1) ticks = 1;

            bool gain = fTask.Text.StartsWith("kill|");
            if (TaskBar.Value >= TaskBar.Maximum)
            {
                ClearAllSelections();

                // 经验
                if (gain && ExpBar.Value >= ExpBar.Maximum)
                {
                    LevelUp();
                }

                // 推进任务
                if (gain && Plots.Items.Count > 1 && QuestBar.Value >= QuestBar.Maximum)
                {
                    CompleteQuest();
                }

                // 推进剧情
                if (PlotBar.Value >= PlotBar.Maximum && gain)
                {
                    InterplotCinematic();
                }

                Dequeue();
            }
            else
            {
                // 以毫秒为单位推进任务进度
                TaskBar.Value = Math.Min(TaskBar.Maximum, TaskBar.Value + (int)elapsed);

                // 在打怪任务中获得经验 (每个 tick 约 100ms)
                if (gain)
                {
                    ExpBar.Value = Math.Min(ExpBar.Maximum, ExpBar.Value + ticks);
                }

                // 任务/剧情进度在任何任务期间推进（除了加载）
                if (Quests.Items.Count > 0)
                {
                    QuestBar.Value = Math.Min(QuestBar.Maximum, QuestBar.Value + ticks);
                }

                if (fTask.Text != "load")
                {
                    PlotBar.Value = Math.Min(PlotBar.Value + ticks, PlotBar.Maximum);
                }
            }
        }

        private void UpdateUI()
        {
            if (FNeedsUiRefresh)
            {
                SyncCharacterFromUI();
                SyncUIFromCharacter();
                FNeedsUiRefresh = false;
            }
        }

        private void MarkUiDirty()
        {
            FNeedsUiRefresh = true;
        }

        private void SyncCharacterFromUI()
        {
            if (FCharacter == null)
                return;

            // Traits
            FCharacter.Name = Get(Traits, "Name");
            FCharacter.Race = Get(Traits, "Race");
            FCharacter.Klass = Get(Traits, "Class");
            FCharacter.Level = GetI(Traits, "Level");

            // Stats
            foreach (var kv in new[] { "STR", "CON", "DEX", "INT", "WIS", "CHA", "HP Max", "MP Max" })
            {
                FCharacter.Stats[kv] = GetI(Stats, kv);
            }

            FCharacter.HitPointsMax = GetI(Stats, "HP Max");
            FCharacter.MagicPointsMax = GetI(Stats, "MP Max");

            // Experience
            FCharacter.Experience = ExpBar.Value;

            // Inventory
            FCharacter.InventoryItems.Clear();
            for (int i = 0; i < Inventory.Items.Count; i++)
            {
                var item = Inventory.Items[i];
                if (item.SubItems.Count < 2) continue;
                string name = item.Text;
                if (!int.TryParse(item.SubItems[1].Text, out int qty))
                    continue;

                if (name.Equals("Gold", StringComparison.OrdinalIgnoreCase))
                {
                    FCharacter.Gold = qty;
                }
                else
                {
                    FCharacter.InventoryItems.Add((name, qty));
                }
            }

            // Equips
            FCharacter.Equips.Clear();
            foreach (ListViewItem item in Equips.Items)
            {
                if (!string.IsNullOrEmpty(item.Text))
                    FCharacter.Equips.Add(item.Text);
            }

            // Spells
            FCharacter.Spells.Clear();
            foreach (ListViewItem item in Spells.Items)
            {
                if (!string.IsNullOrEmpty(item.Text))
                {
                    string level = item.SubItems.Count > 1 ? item.SubItems[1].Text : "";
                    FCharacter.Spells.Add(new SpellEntry { Name = item.Text, Level = level });
                }
            }

            // Quests / Plots
            FCharacter.Quests.Clear();
            FCharacter.QuestCompleted.Clear();
            for (int i = 0; i < Quests.Items.Count; i++)
            {
                FCharacter.Quests.Add(Quests.Items[i].ToString() ?? "");
                FCharacter.QuestCompleted.Add(Quests.GetItemChecked(i));
            }

            FCharacter.Plots.Clear();
            FCharacter.PlotCompleted.Clear();
            for (int i = 0; i < Plots.Items.Count; i++)
            {
                FCharacter.Plots.Add(Plots.Items[i].ToString() ?? "");
                FCharacter.PlotCompleted.Add(Plots.GetItemChecked(i));
            }

            // Progress
            FCharacter.TaskProgress = TaskBar.Value;
            FCharacter.TaskProgressMax = TaskBar.Maximum;
            FCharacter.QuestProgress = QuestBar.Value;
            FCharacter.QuestProgressMax = QuestBar.Maximum;
            FCharacter.PlotProgress = PlotBar.Value;
            FCharacter.PlotProgressMax = PlotBar.Maximum;
            FCharacter.EncumbranceProgress = EncumBar.Value;
            FCharacter.EncumbranceMax = EncumBar.Maximum;
        }

        private void SyncUIFromCharacter()
        {
            if (FCharacter == null)
                return;

            // Traits
            Traits.Items.Clear();
            Put(Traits, "Name", FCharacter.Name);
            Put(Traits, "Race", FCharacter.Race);
            Put(Traits, "Class", FCharacter.Klass);
            Put(Traits, "Level", FCharacter.Level.ToString());

            // Stats
            Stats.Items.Clear();
            foreach (var kv in FCharacter.Stats)
            {
                Put(Stats, kv.Key, kv.Value.ToString());
            }

            // Ensure HP/MP reflect both raw stats and explicit values
            Put(Stats, "HP Max", FCharacter.HitPointsMax.ToString());
            Put(Stats, "MP Max", FCharacter.MagicPointsMax.ToString());

            // Experience
            ExpBar.Maximum = Math.Max(ExpBar.Maximum, 1);
            ExpBar.Value = Math.Min(ExpBar.Maximum, (int)FCharacter.Experience);

            // Inventory
            Inventory.Items.Clear();
            Put(Inventory, "Gold", FCharacter.Gold.ToString());
            foreach (var item in FCharacter.InventoryItems)
            {
                Put(Inventory, item.Name, item.Quantity.ToString());
            }

            // Equips
            Equips.Items.Clear();
            foreach (var eq in FCharacter.Equips)
            {
                // 装备格式："Position +X Item Name" 或 "Position Item Name"
                // 找到第一个空格分割位置
                int firstSpace = eq.IndexOf(' ');
                if (firstSpace > 0)
                {
                    string position = eq.Substring(0, firstSpace);
                    string rest = eq.Substring(firstSpace + 1).Trim();
                    Put(Equips, position, rest);
                }
                else
                {
                    Put(Equips, eq, "");
                }
            }

            // Spells
            Spells.Items.Clear();
            foreach (var spell in FCharacter.Spells)
            {
                Put(Spells, spell.Name, spell.Level);
            }

            // Quests / Plots
            Quests.Items.Clear();
            for (int i = 0; i < FCharacter.Quests.Count; i++)
            {
                string quest = FCharacter.Quests[i];
                bool done = i < FCharacter.QuestCompleted.Count && FCharacter.QuestCompleted[i];
                Quests.Items.Add(quest, done);
            }

            Plots.Items.Clear();
            for (int i = 0; i < FCharacter.Plots.Count; i++)
            {
                string plot = FCharacter.Plots[i];
                bool done = i < FCharacter.PlotCompleted.Count && FCharacter.PlotCompleted[i];
                Plots.Items.Add(plot, done);
            }

            // Progress bars
            TaskBar.Maximum = Math.Max(TaskBar.Maximum, FCharacter.TaskProgressMax);
            TaskBar.Value = Math.Min(TaskBar.Maximum, FCharacter.TaskProgress);
            QuestBar.Maximum = Math.Max(QuestBar.Maximum, FCharacter.QuestProgressMax);
            QuestBar.Value = Math.Min(QuestBar.Maximum, FCharacter.QuestProgress);
            PlotBar.Maximum = Math.Max(PlotBar.Maximum, FCharacter.PlotProgressMax);
            PlotBar.Value = Math.Min(PlotBar.Maximum, FCharacter.PlotProgress);
            EncumBar.Maximum = Math.Max(EncumBar.Maximum, FCharacter.EncumbranceMax);
            EncumBar.Value = Math.Min(EncumBar.Maximum, FCharacter.EncumbranceProgress);
            
            // 恢复在线功能状态
            FPasskey = FCharacter.Passkey;
            FLogin = FCharacter.Login;
            FPassword = FCharacter.Password;
            FHostName = FCharacter.HostName;
            FHostAddr = FCharacter.HostAddr;
            FMotto = FCharacter.Motto;
            FGuild = FCharacter.Guild;
        }

        /// <summary>
        /// 将解析得到的角色数据绑定到当前 UI 并更新状态标签
        /// </summary>
        /// <param name="character">要显示的角色数据</param>
        public void ApplyCharacterToUI(CharacterData character)
        {
            if (character == null) return;
            FCharacter = character;
            // 将数据同步到 UI
            SyncUIFromCharacter();
            // 更新额外的状态标签
            UpdateStatusLabels();
            MarkUiDirty();
        }

        private void UpdateStatusLabels()
        {
            if (FCharacter == null) return;
            try
            {
                HPStatusLabel.Text = $"HP: {FCharacter.HitPoints}/{FCharacter.HitPointsMax}";
                MPStatusLabel.Text = $"MP: {FCharacter.MagicPoints}/{FCharacter.MagicPointsMax}";
                GoldStatusLabel.Text = $"Gold: {FCharacter.Gold}";
                ExpStatusLabel.Text = $"Exp: {FCharacter.Experience}";
            }
            catch
            {
                // 忽略任何更新错误
            }
        }

        private void UpdateStatsList()
        {
            // 清除现有项
            Stats.Items.Clear();
            
            // 添加统计数据
            var statData = new[]
            {
                new ListViewItem(new[] { "Level", FLevel.ToString() }),
                new ListViewItem(new[] { "Experience", FExp.ToString() }),
                new ListViewItem(new[] { "Gold", FGold.ToString() }),
                new ListViewItem(new[] { "Task Progress", $"{FTaskProgress}%" }),
                new ListViewItem(new[] { "Quest Progress", $"{FQuestProgress}%" })
            };
            
            Stats.Items.AddRange(statData);
        }

        private void ConvertGoldToExp()
        {
            // 将金币转换为经验值的功能
            int goldToConvert = Math.Min(100, FGold); // 每次最多转换100金币
            if (goldToConvert > 0)
            {
                int expGain = goldToConvert / 2; // 1:0.5的经验转换率
                FExp += expGain;
                FGold -= goldToConvert;
                
                MessageBox.Show($"Converted {goldToConvert} gold to {expGain} experience!", 
                    "Conversion Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void PerformSpecialAction()
        {
            // 执行特殊操作
            // 可以是触发某种特殊事件或功能
            MessageBox.Show("Special action performed!", "Info", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CompleteCurrentQuest()
        {
            // 完成当前任务
            if (!string.IsNullOrEmpty(FCurrentQuest))
            {
                // 给予奖励
                int questReward = 50 * FLevel; // 根据等级给予奖励
                FExp += questReward;
                
                MessageBox.Show($"Completed quest: {FCurrentQuest}\nRewarded with {questReward} experience!", 
                    "Quest Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                FCurrentQuest = ""; // 清空当前任务
                fQuest.Text = "Quest: None";
            }
            else
            {
                MessageBox.Show("No active quest to complete.", 
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AdvancePlot()
        {
            // 推进剧情
            FPlotProgress += 10;
            if (FPlotProgress > 100)
            {
                FPlotProgress = 0;
            }
            
            MessageBox.Show($"Plot advanced! Current progress: {FPlotProgress}%", 
                "Plot Advance", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 实现原始Lazarus项目中的Navigate功能
        public void Navigate(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open URL: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 实现原始Lazarus项目中的LFSR功能（线性反馈移位寄存器算法）
        public int LFSR(string pt, int salt)
        {
            int result = salt;
            for (int k = 0; k < pt.Length; k++)
            {
                result = (int)pt[k] ^ (result << 1) ^ (1 & ((result >> 31) ^ (result >> 5)));
            }
            for (int k = 0; k < 10; k++)  // 这里显式声明k变量
            {
                result = (result << 1) ^ (1 & ((result >> 31) ^ (result >> 5)));
            }
            return result;
        }

        // 辅助函数：随机选择
        private string Pick(List<string> list)
        {
            if (list.Count == 0) return "";
            return list[random.Next(list.Count)];
        }

        // 辅助函数：随机选择前半部分
        private string PickLow(List<string> list)
        {
            if (list.Count == 0) return "";
            int max = Math.Min(list.Count, (list.Count + 1) / 2);
            return list[random.Next(max)];
        }

        // 辅助函数：概率检查
        private bool Odds(int chance, int outOf)
        {
            return random.Next(outOf) < chance;
        }

        // 辅助函数：随机符号
        private int RandSign()
        {
            return random.Next(2) * 2 - 1;
        }

        // 辅助函数：随机低值
        private int RandomLow(int below)
        {
            return Math.Min(random.Next(below), random.Next(below));
        }

        // 辅助函数：罗马数字转换
        private string IntToRoman(int n)
        {
            string result = "";
            while (Rome(ref n, 10000, ref result, "T")) ;
            Rome(ref n, 9000, ref result, "MT");
            Rome(ref n, 5000, ref result, "A");
            Rome(ref n, 4000, ref result, "MA");
            while (Rome(ref n, 1000, ref result, "M")) ;
            Rome(ref n, 900, ref result, "CM");
            Rome(ref n, 500, ref result, "D");
            Rome(ref n, 400, ref result, "CD");
            while (Rome(ref n, 100, ref result, "C")) ;
            Rome(ref n, 90, ref result, "XC");
            Rome(ref n, 50, ref result, "L");
            Rome(ref n, 40, ref result, "XL");
            while (Rome(ref n, 10, ref result, "X")) ;
            Rome(ref n, 9, ref result, "IX");
            Rome(ref n, 5, ref result, "V");
            Rome(ref n, 4, ref result, "IV");
            while (Rome(ref n, 1, ref result, "I")) ;
            return result;
        }

        private bool Rome(ref int n, int dn, ref string s, string ds)
        {
            bool result = n >= dn;
            if (result)
            {
                n -= dn;
                s += ds;
            }
            return result;
        }

        private int RomanToInt(string s)
        {
            int result = 0;
            while (UnRome(ref s, 10000, "T")) ;
            if (UnRome(ref s, 9000, "MT")) result += 9000;
            if (UnRome(ref s, 5000, "A")) result += 5000;
            if (UnRome(ref s, 4000, "MA")) result += 4000;
            while (UnRome(ref s, 1000, "M")) ;
            if (UnRome(ref s, 900, "CM")) result += 900;
            if (UnRome(ref s, 500, "D")) result += 500;
            if (UnRome(ref s, 400, "CD")) result += 400;
            while (UnRome(ref s, 100, "C")) ;
            if (UnRome(ref s, 90, "XC")) result += 90;
            if (UnRome(ref s, 50, "L")) result += 50;
            if (UnRome(ref s, 40, "XL")) result += 40;
            while (UnRome(ref s, 10, "X")) ;
            if (UnRome(ref s, 9, "IX")) result += 9;
            if (UnRome(ref s, 5, "V")) result += 5;
            if (UnRome(ref s, 4, "IV")) result += 4;
            while (UnRome(ref s, 1, "I")) ;
            return result;
        }

        private bool UnRome(ref string s, int dn, string ds)
        {
            bool result = s.StartsWith(ds);
            if (result)
            {
                s = s.Substring(ds.Length);
            }
            return result;
        }

        // 字符串处理辅助函数
        private string Split(string s, int field, string separator = "|")
        {
            string[] parts = s.Split(separator);
            if (field < parts.Length)
                return parts[field];
            return "";
        }

        private bool EndsWith(string s, string e)
        {
            return s.EndsWith(e);
        }

        private string Plural(string s)
        {
            if (EndsWith(s, "y"))
                return s.Substring(0, s.Length - 1) + "ies";
            else if (EndsWith(s, "us"))
                return s.Substring(0, s.Length - 2) + "i";
            else if (EndsWith(s, "ch") || EndsWith(s, "x") || EndsWith(s, "s"))
                return s + "es";
            else if (EndsWith(s, "f"))
                return s.Substring(0, s.Length - 1) + "ves";
            else if (EndsWith(s, "man") || EndsWith(s, "Man"))
                return s.Substring(0, s.Length - 2) + "en";
            else
                return s + "s";
        }

        private string Indefinite(string s, int qty)
        {
            if (qty == 1)
            {
                if ("AEIOUaeiou".Contains(s[0]))
                    return "an " + s;
                else
                    return "a " + s;
            }
            else
            {
                return qty + " " + Plural(s);
            }
        }

        private string Definite(string s, int qty)
        {
            if (qty > 1)
                s = Plural(s);
            return "the " + s;
        }

        private string Sick(int m, string s)
        {
            switch (m)
            {
                case -5: case 5: return "dead " + s;
                case -4: case 4: return "comatose " + s;
                case -3: case 3: return "crippled " + s;
                case -2: case 2: return "sick " + s;
                case -1: case 1: return "undernourished " + s;
                default: return m + s;
            }
        }

        private string Young(int m, string s)
        {
            switch (-m)
            {
                case -5: case 5: return "foetal " + s;
                case -4: case 4: return "baby " + s;
                case -3: case 3: return "preadolescent " + s;
                case -2: case 2: return "teenage " + s;
                case -1: case 1: return "underage " + s;
                default: return m + s;
            }
        }

        private string Big(int m, string s)
        {
            switch (m)
            {
                case 1: case -1: return "greater " + s;
                case 2: case -2: return "massive " + s;
                case 3: case -3: return "enormous " + s;
                case 4: case -4: return "giant " + s;
                case 5: case -5: return "titanic " + s;
                default: return s;
            }
        }

        private string Special(int m, string s)
        {
            switch (-m)
            {
                case 1: case -1:
                    if (s.Contains(" "))
                        return "veteran " + s;
                    else
                        return "Battle-" + s;
                case 2: case -2: return "cursed " + s;
                case 3: case -3:
                    if (s.Contains(" "))
                        return "warrior " + s;
                    else
                        return "Were-" + s;
                case 4: case -4: return "undead " + s;
                case 5: case -5: return "demon " + s;
                default: return s;
            }
        }

        private string ProperCase(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return char.ToUpper(s[0]) + s.Substring(1).ToLower();
        }

        // 任务系统
        private void Task(string caption, int msec)
        {
            SetStatus(caption + "...");
            TaskBar.Value = 0;
            TaskBar.Maximum = msec;
            MarkUiDirty();
        }

        private void Dequeue()
        {
            while (TaskDone())
            {
                if (fTask.Text.StartsWith("kill|"))
                {
                    if (fTask.Text.Contains("*"))
                    {
                        WinItem();
                    }
                    else if (fTask.Text.Split('|').Length > 3)
                    {
                        string item = fTask.Text.Split('|')[3];
                        if (!string.IsNullOrEmpty(item))
                        {
                            Add(Inventory, item.ToLower(), 1);
                        }
                    }
                }
                else if (fTask.Text == "buying")
                {
                    Add(Inventory, "Gold", -EquipPrice());
                    WinEquip();
                }
                else if (fTask.Text == "market" || fTask.Text == "sell")
                {
                    if (fTask.Text == "sell")
                    {
                        int goldValue = int.Parse(Inventory.Items[1].SubItems[1].Text) * GetI(Traits, "Level");
                        if (Inventory.Items.Count > 1 && Inventory.Items[1].Text.Contains(" of "))
                        {
                            goldValue *= (1 + RandomLow(10)) * (1 + RandomLow(GetI(Traits, "Level")));
                        }
                        Inventory.Items.RemoveAt(1);
                        Add(Inventory, "Gold", goldValue);
                    }
                    if (Inventory.Items.Count > 1)
                    {
                        Task("Selling " + Inventory.Items[1].Text, 1000);
                        fTask.Text = "sell";
                        return;
                    }
                }

                string oldTask = fTask.Text;
                fTask.Text = "";
                if (fQueue.Items.Count > 0)
                {
                    string queueItem = fQueue.Items[0]?.ToString() ?? "";
                    string action = Split(queueItem, 0);
                    int n = int.Parse(Split(queueItem, 1));
                    string s = Split(queueItem, 2);
                    if (action == "task" || action == "plot")
                    {
                        if (action == "plot")
                        {
                            CompleteAct();
                            s = "Loading " + LastHistoryEntry(Plots);
                        }
                        Task(s, n * 1000);
                        fQueue.Items.RemoveAt(0);
                    }
                    else
                    {
                        throw new Exception("Invalid queue action");
                    }
                }
                else if (EncumBar.Value >= EncumBar.Maximum)
                {
                    Task("Heading to market to sell loot", 4000);
                    fTask.Text = "market";
                }
                else if (!oldTask.StartsWith("kill|") && oldTask != "heading")
                {
                    if (GetI(Inventory, "Gold") > EquipPrice())
                    {
                        Task("Negotiating purchase of better equipment", 5000);
                        fTask.Text = "buying";
                    }
                    else
                    {
                        Task("Heading to the killing fields", 4000);
                        fTask.Text = "heading";
                    }
                }
                else
                {
                    int level = GetI(Traits, "Level");
                    int l = level;
                    string monsterTask = MonsterTask(ref level);
                    int tagValue = GetControlTagInt(InventoryLabelAlsoGameStyle);
                    int n = (2 * tagValue * level * 1000) / Math.Max(l, 1);
                    Task("Executing " + monsterTask, n);
                }
            }

            // 标记 UI 需要刷新以反映最新的角色状态
            MarkUiDirty();
        }

        private bool TaskDone()
        {
            return TaskBar.Value >= TaskBar.Maximum;
        }

        private void Q(string s)
        {
            fQueue.Items.Add(s);
            Dequeue();
        }

        private string MonsterTask(ref int level)
        {
            int qty = 1;
            string monster = "";
            bool definite = false;
            int lev = 0; // Declare lev at function scope

            for (int i = level; i >= 1; i--)
            {
                if (Odds(2, 5)) level += RandSign();
            }
            if (level < 1) level = 1;

            if (Odds(1, 25))
            {
                monster = " " + Pick(K.Races) + " " + Pick(K.Klasses);
                if (Odds(1, 2))
                    monster = "passing" + monster;
                else
                {
                    monster = PickLow(K.Titles) + " " + GenerateName() + " the" + monster;
                    definite = true;
                }
                fTask.Text = monster + "|" + level + "|*";
            }
            else if (!string.IsNullOrEmpty(fQuest.Text) && Odds(1, 4))
            {
                int questIndex = 0;
                if (fQuest.Tag is int qi)
                {
                    questIndex = qi;
                }
                else if (int.TryParse(fQuest.Tag?.ToString(), out var parsedIndex))
                {
                    questIndex = parsedIndex;
                }
                questIndex = Math.Max(0, Math.Min(questIndex, K.Monsters.Count - 1));
                string questMonster = K.Monsters[questIndex];
                lev = int.Parse(Split(questMonster, 1));
                fTask.Text = questMonster;
            }
            else
            {
                monster = Pick(K.Monsters);
                lev = int.Parse(Split(monster, 1));
                for (int i = 1; i < 5; i++)
                {
                    string m1 = Pick(K.Monsters);
                    int b1 = int.Parse(Split(m1, 1));
                    if (Math.Abs(level - b1) < Math.Abs(level - lev))
                    {
                        monster = m1;
                        lev = b1;
                    }
                }
            }

            fTask.Text = monster;
            string result = Split(monster, 0);
            fTask.Text = "kill|" + fTask.Text;

            if (level - lev > 10)
            {
                qty = (level + RandomLow(lev)) / Math.Max(lev, 1);
                if (qty < 1) qty = 1;
                level /= qty;
            }

            if (level - lev <= -10)
            {
                result = "imaginary " + result;
            }
            else if (level - lev < -5)
            {
                int i = 10 + (level - lev);
                i = 5 - RandomLow(i + 1);
                result = Sick(i, Young(lev - level - i, result));
            }
            else if (level - lev < 0 && RandomLow(2) == 1)
            {
                result = Sick(level - lev, result);
            }
            else if (level - lev < 0)
            {
                result = Young(level - lev, result);
            }
            else if (level - lev >= 10)
            {
                result = "messianic " + result;
            }
            else if (level - lev > 5)
            {
                int i = 10 - (level - lev);
                i = 5 - RandomLow(i + 1);
                result = Big(i, Special(level - lev - i, result));
            }
            else if (level - lev > 0 && RandomLow(2) == 1)
            {
                result = Big(level - lev, result);
            }
            else if (level - lev > 0)
            {
                result = Special(level - lev, result);
            }

            int tempLevel = level;
            level = tempLevel * qty;

            if (!definite) result = Indefinite(result, qty);
            return result;
        }

        private string GenerateName()
        {
            string[] parts = { "br,cr,dr,fr,gr,j,kr,l,m,n,pr,,r,sh,tr,v,wh,x,y,z",
                               "a,a,e,e,i,i,o,o,u,u,ae,ie,oo,ou",
                               "b,ck,d,g,k,m,n,p,t,v,x,z" };
            string result = "";
            for (int i = 0; i < 6; i++)
            {
                string[] choices = parts[i % 3].Split(',');
                result += Pick(choices.Where(c => !string.IsNullOrEmpty(c)).ToList());
            }
            return char.ToUpper(result[0]) + result.Substring(1);
        }

        private int EquipPrice()
        {
            int level = GetI(Traits, "Level");
            return 5 * level * level + 10 * level + 20;
        }

        private void WinEquip()
        {
            int posn = random.Next(Equips.Items.Count);
            string stuff = (posn == 0) ? K.Weapons[random.Next(K.Weapons.Count)] :
                          (posn == 1) ? K.Shields[random.Next(K.Shields.Count)] :
                          K.Armors[random.Next(K.Armors.Count)];
            string name = Split(stuff, 0);
            int qual = int.Parse(Split(stuff, 1));
            int plus = GetI(Traits, "Level") - qual;
            List<string> attrib = (posn == 0) ? K.OffenseAttrib : K.DefenseAttrib;
            string modifier = "";
            int count = 0;
            while (count < 2 && plus != 0)
            {
                string mod = Pick(attrib);
                int q = int.Parse(Split(mod, 1));
                mod = Split(mod, 0);
                if (name.Contains(mod)) continue;
                if (Math.Abs(plus) < Math.Abs(q)) continue;
                modifier += mod + " ";
                plus -= q;
                count++;
            }
            if (plus != 0) modifier += plus + " ";
            if (plus > 0) modifier += "+";
            Put(Equips, posn, modifier + name);
            MarkUiDirty();
        }

        private void WinSpell()
        {
            int maxWis = Math.Min(GetI(Stats, "WIS") + GetI(Traits, "Level"), K.Spells.Count);
            string spell = K.Spells[RandomLow(maxWis)];
            AddR(Spells, spell, 1);
            MarkUiDirty();
        }

        private void WinStat()
        {
            int i;
            long t = 0;
            for (i = 0; i < 6; i++)
            {
                t += GetI(Stats, Stats.Items[i].Text) * GetI(Stats, Stats.Items[i].Text);
            }
            long r = (long)(random.NextDouble() * t);
            i = -1;
            while (r >= 0)
            {
                i++;
                r -= GetI(Stats, Stats.Items[i].Text) * GetI(Stats, Stats.Items[i].Text);
            }
            Add(Stats, Stats.Items[i].Text, 1);
            MarkUiDirty();
        }

        private void WinItem()
        {
            if (random.Next(999) < Inventory.Items.Count)
            {
                string item = Inventory.Items[random.Next(Inventory.Items.Count)].Text;
                Add(Inventory, item, 1);
            }
            else
            {
                string item = InterestingItem();
                Add(Inventory, item, 1);
            }
            MarkUiDirty();
        }

        private string InterestingItem()
        {
            return Pick(K.ItemAttrib) + " " + Pick(K.Specials) + " of " + Pick(K.ItemOfs);
        }

        private string BoringItem()
        {
            return Pick(K.BoringItems);
        }

        private void CompleteQuest()
        {
            QuestBar.Value = 0;
            QuestBar.Maximum = 50 + random.Next(100);
            if (Quests.Items.Count > 0)
            {
                SetHistoryEntryChecked(Quests, Quests.Items.Count - 1, true);
                switch (random.Next(4))
                {
                    case 0: WinSpell(); break;
                    case 1: WinEquip(); break;
                    case 2: WinStat(); break;
                    case 3: WinItem(); break;
                }
            }

            while (Quests.Items.Count > 99) Quests.Items.RemoveAt(0);

            string questText = "";
            switch (random.Next(5))
            {
                case 0:
                    int level = GetI(Traits, "Level");
                    int lev = 0;
                    string monster = "";
                    for (int i = 1; i <= 4; i++)
                    {
                        string m = K.Monsters[random.Next(K.Monsters.Count)];
                        int l = int.Parse(Split(m, 1));
                        if (i == 1 || Math.Abs(l - level) < Math.Abs(lev - level))
                        {
                            monster = m;
                            lev = l;
                            fQuest.Text = m;
                            fQuest.Tag = random.Next(K.Monsters.Count);
                        }
                    }
                    questText = "Exterminate " + Definite(Split(monster, 0), 2);
                    break;
                case 1:
                    fQuest.Text = InterestingItem();
                    questText = "Seek " + Definite(fQuest.Text, 1);
                    fQuest.Text = "";
                    break;
                case 2:
                    fQuest.Text = BoringItem();
                    questText = "Deliver this " + fQuest.Text;
                    fQuest.Text = "";
                    break;
                case 3:
                    fQuest.Text = BoringItem();
                    questText = "Fetch me " + Indefinite(fQuest.Text, 1);
                    fQuest.Text = "";
                    break;
                case 4:
                    level = GetI(Traits, "Level");
                    monster = "";
                    lev = 0;
                    for (int i = 1; i <= 2; i++)
                    {
                        string m = K.Monsters[random.Next(K.Monsters.Count)];
                        int l = int.Parse(Split(m, 1));
                        if (i == 1 || Math.Abs(l - level) < Math.Abs(lev - level))
                        {
                            monster = m;
                            lev = l;
                        }
                    }
                    questText = "Placate " + Definite(Split(monster, 0), 2);
                    fQuest.Text = "";
                    break;
            }

            AddHistoryEntry(Quests, questText, false);
            SaveGame();
            MarkUiDirty();
        }

        private void CompleteAct()
        {
            PlotBar.Value = 0;
            PlotBar.Maximum = 60 * 60 * (1 + 5 * Plots.Items.Count);
            if (Plots.Items.Count > 0)
            {
                SetHistoryEntryChecked(Plots, Plots.Items.Count - 1, true);
                if (Plots.Items.Count > 2) WinItem();
                if (Plots.Items.Count > 3) WinEquip();
            }
            AddHistoryEntry(Plots, "Act " + IntToRoman(Plots.Items.Count), false);
            SaveGame();
            MarkUiDirty();
        }

        private void InterplotCinematic()
        {
            string nemesis = "";
            int i, s;
            switch (random.Next(3))
            {
                case 0:
                    Q("task|1|Exhausted, you arrive at a friendly oasis in a hostile land");
                    Q("task|2|You greet old friends and meet new allies");
                    Q("task|2|You are privy to a council of powerful do-gooders");
                    Q("task|1|There is much to be done. You are chosen!");
                    break;
                case 1:
                    nemesis = Pick(K.ImpressiveTitles);
                    Q("task|1|Your quarry is in sight, but a mighty enemy bars your path!");
                    Q("task|4|A desperate struggle commences with " + nemesis);
                    s = random.Next(3);
                    for (i = 1; i <= random.Next(Plots.Items.Count) + 1; i++)
                    {
                        s += 1 + random.Next(2);
                        switch (s % 3)
                        {
                            case 0: Q("task|2|Locked in grim combat with " + nemesis); break;
                            case 1: Q("task|2|" + nemesis + " seems to have the upper hand"); break;
                            case 2: Q("task|2|You seem to gain the advantage over " + nemesis); break;
                        }
                    }
                    Q("task|3|Victory! " + nemesis + " is slain! Exhausted, you lose consciousness");
                    Q("task|2|You awake in a friendly place, but the road awaits");
                    break;
                case 2:
                    nemesis = Pick(K.ImpressiveTitles);
                    Q("task|2|Oh sweet relief! You've reached the kind protection of " + nemesis);
                    Q("task|3|There is rejoicing, and an unnerving encounter with " + nemesis + " in private");
                    Q("task|2|You forget your " + BoringItem() + " and go back to get it");
                    Q("task|2|What's this!? You overhear something shocking!");
                    Q("task|2|Could " + nemesis + " be a dirty double-dealer?");
                    Q("task|3|Who can possibly be trusted with this news!? -- Oh yes, of course");
                    break;
            }
            Q("plot|2|Loading");
        }

        private string NamedMonster(int level)
        {
            string result = "";
            int lev = 0;
            for (int i = 1; i <= 5; i++)
            {
                string m = Pick(K.Monsters);
                int l = int.Parse(Split(m, 1));
                if (string.IsNullOrEmpty(result) || Math.Abs(level - l) < Math.Abs(level - lev))
                {
                    result = Split(m, 0);
                    lev = l;
                }
            }
            return GenerateName() + " the " + result;
        }

        private string ImpressiveGuy()
        {
            string result = Pick(K.ImpressiveTitles);
            if (random.Next(2) == 0)
                result = "the " + result + " of the " + Plural(Split(Pick(K.Races), 0));
            else
                result = result + " " + GenerateName() + " of " + GenerateName();
            return result;
        }

        private void LevelUp()
        {
            Add(Traits, "Level", 1);
            Add(Stats, "HP Max", GetI(Stats, "CON") / 3 + 1 + random.Next(4));
            Add(Stats, "MP Max", GetI(Stats, "INT") / 3 + 1 + random.Next(4));
            for (int i = 0; i < 2; i++) WinStat();
            WinSpell();
            ExpBar.Value = 0;
            ExpBar.Maximum = LevelUpTime(GetI(Traits, "Level"));
            SaveGame();
            MarkUiDirty();
        }

        private int LevelUpTime(int level)
        {
            return (int)(20 + Math.Pow(1.15, level)) * 60;
        }

        private void ClearAllSelections()
        {
            Traits.SelectedIndices.Clear();
            Stats.SelectedIndices.Clear();
            Equips.SelectedIndices.Clear();
            Spells.SelectedIndices.Clear();
            Inventory.SelectedIndices.Clear();
        }

        private string GetControlHint(Control control)
        {
            return control?.AccessibleDescription ?? string.Empty;
        }

        private void SetControlHint(Control control, string? hint)
        {
            if (control != null)
                control.AccessibleDescription = hint ?? string.Empty;
        }

        private int GetControlTagInt(Control control)
        {
            if (control?.Tag is int i)
                return i;
            if (control?.Tag is string s && int.TryParse(s, out var parsed))
                return parsed;
            return 0;
        }

        private void SetControlTagInt(Control control, int value)
        {
            if (control != null)
                control.Tag = value;
        }

        private void SetHistoryEntryChecked(CheckedListBox list, int index, bool isChecked)
        {
            if (index < 0 || index >= list.Items.Count) return;
            FUpdatingHistoryLists = true;
            try
            {
                list.SetItemChecked(index, isChecked);
            }
            finally
            {
                FUpdatingHistoryLists = false;
            }
        }

        private void AddHistoryEntry(CheckedListBox list, string entryText, bool isChecked)
        {
            int index = list.Items.Add(entryText);
            SetHistoryEntryChecked(list, index, isChecked);
            list.TopIndex = index;
        }

        private string? LastHistoryEntry(CheckedListBox list)
        {
            return list.Items.Count == 0 ? null : list.Items[list.Items.Count - 1].ToString();
        }



        public void Add(ListView list, string key, int value)
        {
            // 添加值到指定键
            string currentValue = Get(list, key);
            if (string.IsNullOrEmpty(currentValue))
            {
                Put(list, key, value.ToString());
            }
            else
            {
                if (int.TryParse(currentValue, out int intValue))
                {
                    Put(list, key, (intValue + value).ToString());
                }
                else
                {
                    Put(list, key, value.ToString());
                }
            }
        }

        public void AddR(ListView list, string key, int value)
        {
            // 添加或替换值到指定键，并累加现有值
            string currentValue = Get(list, key);
            int currentInt = RomanToInt(currentValue);
            int newValue = value + currentInt;
            Put(list, key, IntToRoman(newValue));
        }

        private void Put(ListView list, string key, string value)
        {
            // 在列表中放置键值对
            foreach (ListViewItem item in list.Items)
            {
                if (item.Text == key)
                {
                    if (item.SubItems.Count > 1)
                    {
                        item.SubItems[1].Text = value;
                    }
                    else
                    {
                        item.SubItems.Add(value);
                    }
                    item.Selected = true;
                    item.EnsureVisible();
                    return;
                }
            }
            // 如果键不存在，添加新项
            ListViewItem newItem = new ListViewItem(key);
            newItem.SubItems.Add(value);
            list.Items.Add(newItem);
            newItem.Selected = true;
            newItem.EnsureVisible();
        }

        private void Put(ListView list, int pos, string value)
        {
            // 在指定位置放置值
            if (pos >= 0 && pos < list.Items.Count)
            {
                ListViewItem item = list.Items[pos];
                if (item.SubItems.Count > 1)
                {
                    item.SubItems[1].Text = value;
                }
                else
                {
                    item.SubItems.Add(value);
                }
                item.Selected = true;
                item.EnsureVisible();
            }
        }

        public string Get(ListView list, string key)
        {
            // 获取指定键的值
            foreach (ListViewItem item in list.Items)
            {
                if (item.Text == key && item.SubItems.Count > 1)
                {
                    return item.SubItems[1].Text;
                }
            }
            return string.Empty;
        }

        public int GetI(ListView list, string key)
        {
            // 获取指定键的整数值
            string value = Get(list, key);
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return 0;
        }

        // 实现存档功能
        public bool SaveGame()
        {
            try
            {
                // 在保存前，将 MainForm 的在线状态同步到 CharacterData
                if (FCharacter != null)
                {
                    FCharacter.Passkey = FPasskey;
                    FCharacter.Login = FLogin;
                    FCharacter.Password = FPassword;
                    FCharacter.HostName = FHostName;
                    FCharacter.HostAddr = FHostAddr;
                    FCharacter.Motto = FMotto;
                    FCharacter.Guild = FGuild;
                }
                
                string fileName = GameSaveName();
                
                // 如果需要备份且存档文件存在，则创建备份
                if (FMakeBackups && File.Exists(fileName))
                {
                    string backupName = Path.ChangeExtension(fileName, ".bak");
                    if (File.Exists(backupName))
                        File.Delete(backupName);
                    File.Copy(fileName, backupName);
                }

                // 创建内存流来保存数据
                using (var memoryStream = new MemoryStream())
                {
                    WriteSaveData(memoryStream);
                    memoryStream.Position = 0;

                    // 创建文件流并压缩数据（与原始 Pascal 存档兼容的 zlib/Deflate 格式）
                    using (var fileStream = new FileStream(fileName, FileMode.Create))
                    using (var compressor = new DeflateStream(fileStream, CompressionLevel.Optimal, leaveOpen: true))
                    {
                        memoryStream.CopyTo(compressor);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving game: {ex.Message}", "Save Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void WriteSaveData(Stream stream)
        {
            // 写入存档签名
            byte[] signatureBytes = Encoding.UTF8.GetBytes(kSaveSignature);
            stream.Write(signatureBytes, 0, signatureBytes.Length);

            // 使用BinaryWriter写入数据
            using (var writer = new BinaryWriter(stream, Encoding.UTF8, true))
            {
                // 写入版本号
                writer.Write(kSaveVersion);

                // 写入各种列表数据
                WriteListView(writer, Traits);
                WriteListView(writer, Stats);
                WriteListView(writer, Equips);
                WriteListView(writer, Spells);
                WriteListView(writer, Inventory);
                
                // 写入CheckListBox数据
                WriteCheckListBox(writer, Plots);
                WriteCheckListBox(writer, Quests);

                // 写入进度条数据
                WriteProgressBar(writer, QuestBar);
                WriteProgressBar(writer, PlotBar);
                WriteProgressBar(writer, ExpBar);
                WriteProgressBar(writer, TaskBar);
                WriteProgressBar(writer, EncumBar);

                // 写入其他UI元素数据（与原始 Pascal 存档格式兼容）
                writer.Write(Label1.Tag?.ToString() ?? string.Empty); // guild
                writer.Write(GetControlTagInt(InventoryLabelAlsoGameStyle));
                writer.Write(Kill.Text ?? string.Empty);
                writer.Write(fTask.Text ?? string.Empty);
                writer.Write(fQuest.Text ?? string.Empty);
                writer.Write(GetControlTagInt(fQuest));

                // 写入队列数据
                WriteStringList(writer, fQueue);
            }
        }

        private void ReadSaveData(Stream stream)
        {
            // 读取存档签名
            byte[] signatureBytes = new byte[kSaveSignature.Length];
            int bytesRead = stream.Read(signatureBytes, 0, signatureBytes.Length);
            if (bytesRead != signatureBytes.Length)
            {
                throw new Exception("Save file is incomplete.");
            }

            string signature = Encoding.UTF8.GetString(signatureBytes);
            if (signature != kSaveSignature)
            {
                throw new Exception("Unknown save file format.");
            }

            using (var reader = new BinaryReader(stream, Encoding.UTF8, true))
            {
                // 读取版本号
                int version = reader.ReadInt32();
                if (version != kSaveVersion)
                {
                    throw new Exception($"Unsupported save version {version}. Saves from earlier builds are no longer supported.");
                }

                // 读取各种列表数据
                ReadListView(reader, Traits);
                ReadListView(reader, Stats);
                ReadListView(reader, Equips);
                ReadListView(reader, Spells);
                ReadListView(reader, Inventory);

                // 读取CheckListBox数据
                FUpdatingHistoryLists = true;
                try
                {
                    ReadCheckListBox(reader, Plots);
                    ReadCheckListBox(reader, Quests);
                }
                finally
                {
                    FUpdatingHistoryLists = false;
                }

                // 读取进度条数据
                ReadProgressBar(reader, QuestBar);
                ReadProgressBar(reader, PlotBar);
                ReadProgressBar(reader, ExpBar);
                ReadProgressBar(reader, TaskBar);
                ReadProgressBar(reader, EncumBar);

                // 读取其他UI元素数据（与原始 Pascal 存档格式兼容）
                Label1.Tag = reader.ReadString(); // guild
                SetControlTagInt(InventoryLabelAlsoGameStyle, reader.ReadInt32());
                Kill.Text = reader.ReadString();
                fTask.Text = reader.ReadString();
                fQuest.Text = reader.ReadString();
                SetControlTagInt(fQuest, reader.ReadInt32());

                // 读取队列数据
                ReadStringList(reader, fQueue);
            }
        }

        private void WriteListView(BinaryWriter writer, ListView listView)
        {
            // Match the original Pascal save format: Hint(String), Tag(Integer), ItemCount(Integer)
            writer.Write(GetControlHint(listView));
            writer.Write(GetControlTagInt(listView));
            writer.Write(listView.Items.Count);
            
            foreach (ListViewItem item in listView.Items)
            {
                writer.Write(item.Text ?? string.Empty);
                writer.Write(item.StateImageIndex);
                
                // SubItems[0] is the main item text, so we start from index 1
                int subItemCount = Math.Max(0, item.SubItems.Count - 1);
                writer.Write(subItemCount);
                
                for (int i = 1; i < item.SubItems.Count; i++)
                {
                    writer.Write(item.SubItems[i].Text ?? string.Empty);
                }
            }
        }

        private void ReadListView(BinaryReader reader, ListView listView)
        {
            // Match the original Pascal save format: Hint(String), Tag(Integer), ItemCount(Integer)
            string hint = reader.ReadString();
            SetControlHint(listView, hint);
            int tagValue = reader.ReadInt32();
            SetControlTagInt(listView, tagValue);

            int count = reader.ReadInt32();
            listView.BeginUpdate();
            try
            {
                listView.Items.Clear();
                for (int i = 0; i < count; i++)
                {
                    string text = reader.ReadString();
                    int stateIndex = reader.ReadInt32();
                    int subItemCount = reader.ReadInt32();
                    
                    var item = new ListViewItem(text);
                    item.StateImageIndex = stateIndex;
                    for (int j = 0; j < subItemCount; j++)
                    {
                        string subItemText = reader.ReadString();
                        item.SubItems.Add(subItemText);
                    }
                    
                    listView.Items.Add(item);
                }
            }
            finally
            {
                listView.EndUpdate();
            }
        }

        private void WriteCheckListBox(BinaryWriter writer, CheckedListBox listBox)
        {
            // Match the original Pascal save format: Hint(String), Tag(Integer), ItemCount(Integer)
            writer.Write(GetControlHint(listBox));
            writer.Write(GetControlTagInt(listBox));
            writer.Write(listBox.Items.Count);
            for (int i = 0; i < listBox.Items.Count; i++)
            {
                writer.Write(listBox.Items[i].ToString() ?? "");
                writer.Write(listBox.GetItemChecked(i));
            }
        }

        private void ReadCheckListBox(BinaryReader reader, CheckedListBox listBox)
        {
            // Match the original Pascal save format: Hint(String), Tag(Integer), ItemCount(Integer)
            string hint = reader.ReadString();
            SetControlHint(listBox, hint);
            int tagValue = reader.ReadInt32();
            SetControlTagInt(listBox, tagValue);

            int count = reader.ReadInt32();
            listBox.Items.Clear();

            for (int i = 0; i < count; i++)
            {
                string itemText = reader.ReadString();
                bool isChecked = reader.ReadBoolean();

                listBox.Items.Add(itemText, isChecked);
            }
        }

        private void WriteProgressBar(BinaryWriter writer, ProgressBar progressBar)
        {
            // Match the original Pascal save format: Max(Integer), Position(Integer), Hint(String)
            writer.Write(progressBar.Maximum);
            writer.Write(progressBar.Value);
            writer.Write(GetControlHint(progressBar));
        }

        private void ReadProgressBar(BinaryReader reader, ProgressBar progressBar)
        {
            progressBar.Maximum = reader.ReadInt32();
            int value = reader.ReadInt32();
            progressBar.Value = Math.Max(0, Math.Min(progressBar.Maximum, value)); // Ensure value is within range
            string hint = reader.ReadString();
            SetControlHint(progressBar, hint);
        }

        private void WriteStringList(BinaryWriter writer, ListBox listBox)
        {
            writer.Write(listBox.Items.Count);
            foreach (var item in listBox.Items)
            {
                writer.Write(item?.ToString() ?? "");
            }
        }

        private void ReadStringList(BinaryReader reader, ListBox listBox)
        {
            int count = reader.ReadInt32();
            listBox.Items.Clear();
            
            for (int i = 0; i < count; i++)
            {
                string item = reader.ReadString();
                listBox.Items.Add(item);
            }
        }

        private void ExportCharSheet()
        {
            try
            {
                string fileName = Path.ChangeExtension(GameSaveName(), ".sheet");
                File.WriteAllText(fileName, CharSheet());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting character sheet: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string CharSheet()
        {
            var sb = new StringBuilder();
            sb.AppendLine(Get(Traits, "Name"));
            sb.AppendLine($"{Get(Traits, "Race")} {Get(Traits, "Class")}");
            sb.AppendLine($"Level {GetI(Traits, "Level")} (exp. {ExpBar.Value}/{ExpBar.Maximum})");
            sb.AppendLine();
            if (Plots.Items.Count > 0)
                sb.AppendLine($"Plot stage: {LastHistoryEntry(Plots)} ({PlotBar.Value}/{PlotBar.Maximum})");
            if (Quests.Items.Count > 0)
                sb.AppendLine($"Quest: {LastHistoryEntry(Quests)} ({QuestBar.Value}/{QuestBar.Maximum})");
            sb.AppendLine();
            sb.AppendLine("Stats:");
            int str = GetI(Stats, "STR");
            int con = GetI(Stats, "CON");
            int dex = GetI(Stats, "DEX");
            int intel = GetI(Stats, "INT");
            int wis = GetI(Stats, "WIS");
            int cha = GetI(Stats, "CHA");
            int hpMax = GetI(Stats, "HP Max");
            int mpMax = GetI(Stats, "MP Max");

            sb.AppendLine("  STR " + str);
            sb.AppendLine("  CON " + con);
            sb.AppendLine("  DEX " + dex);
            sb.AppendLine("  INT " + intel + "      HP Max " + hpMax);
            sb.AppendLine("  WIS " + wis + "      MP Max " + mpMax);
            sb.AppendLine("  CHA " + cha);
            sb.AppendLine();
            sb.AppendLine("Equipment:");
            for (int i = 0; i < Equips.Items.Count; i++)
            {
                if (Get(Equips, i.ToString()) != "")
                    sb.AppendLine($"  {Equips.Items[i].Text.PadRight(12)}{Get(Equips, i.ToString())}");
            }
            sb.AppendLine();
            sb.AppendLine("Spell Book:");
            for (int i = 1; i < Spells.Items.Count; i++)
            {
                sb.AppendLine($"  {Spells.Items[i].Text} {Get(Spells, i.ToString())}");
            }
            sb.AppendLine();
            sb.AppendLine($"Inventory ({EncumBar.Value}/{EncumBar.Maximum}):");
            sb.AppendLine("  " + Indefinite("gold piece", GetI(Inventory, "Gold")));
            for (int i = 2; i < Inventory.Items.Count; i++)
            {
                string itemText = Inventory.Items[i].Text;
                int qty = GetI(Inventory, i.ToString());
                if (itemText.Contains(" of "))
                    sb.AppendLine("  " + Definite(itemText, qty));
                else
                    sb.AppendLine("  " + Indefinite(itemText, qty));
            }
            sb.AppendLine();
            sb.AppendLine("-- " + DateTime.Now);
            sb.AppendLine("-- Progress Quest 6.4 - http://progressquest.com/");
            return sb.ToString();
        }

        private void Brag(string trigger)
        {
            if (FExportSheets)
                ExportCharSheet();
        }

        private string GameSaveName()
        {
            if (string.IsNullOrEmpty(FSaveFileName))
            {
                // 获取角色名字作为文件名
                string charName = Get(Traits, "Name");
                if (string.IsNullOrEmpty(charName)) charName = "Player";
                
                FSaveFileName = $"{charName}{kFileExt}";
            }
            return FSaveFileName;
        }

        private string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return "Player";
            var invalidChars = Path.GetInvalidFileNameChars();
            var clean = new string(fileName.Where(c => !invalidChars.Contains(c)).ToArray()).Trim();
            if (string.IsNullOrEmpty(clean)) clean = "Player";
            return clean;
        }

        private void StartNewGame(CharacterData? character = null)
        {
            // 如果提供了角色，则初始化角色属性
            if (character != null)
            {
                FCharacter = character;

                string sanitized = SanitizeFileName(character.Name);
                FSaveFileName = sanitized + kFileExt;

                Put(Traits, "Name", character.Name);
                Put(Traits, "Race", character.Race);
                Put(Traits, "Class", character.Klass);
                Put(Traits, "Level", character.Level.ToString());

                // 初始化属性
                foreach (var stat in character.Stats)
                {
                    Put(Stats, stat.Key, stat.Value.ToString());
                }

                Put(Stats, "HP Max", character.HitPointsMax.ToString());
                Put(Stats, "MP Max", character.MagicPointsMax.ToString());

                Put(Equips, "Weapon", "Sharp Stick");
                Put(Inventory, "Gold", "0");
                InventoryLabelAlsoGameStyle.Tag = 3;
                fQuest.Tag = 0;
                ClearAllSelections();

                MarkUiDirty();
            }

            ExpBar.Value = 0;
            ExpBar.Maximum = LevelUpTime(1);
            fTask.Text = "load";
            fQuest.Text = "";
            fQueue.Items.Clear();
            Task("Loading", 2000);
            Q("task|10|Experiencing an enigmatic and foreboding night vision");
            Q("task|6|Much is revealed about that wise old bastard you'd underestimated");
            Q("task|6|A shocking series of events leaves you alone and bewildered, but resolute");
            Q("task|4|Drawing upon an unexpected reserve of determination, you set out on a long and dangerous journey");
            Q("plot|2|Loading");

            StartTimer();
            SaveGame();
            Brag("s");
        }

        public void LoadGame(string fileName)
        {
            FSaveFileName = fileName;
            try
            {
                // 首先尝试通过 SaveGameManager 加载（包含现代 C# 存档与 Delphi 遗留存档）
                try
                {
                    var loaded = SaveGameManager.LoadGame(fileName);
                    FCharacter = loaded ?? new CharacterData();
                    // 将模型同步到 UI
                    SyncUIFromCharacter();
                    MarkUiDirty();
                    StartTimer();
                    TriggerAutosizes();
                    return;
                }
                catch
                {
                    // 如果 SaveGameManager 无法处理，退回到旧的二进制/Deflate 解析（兼容本地旧格式）
                }

                using (var fs = new FileStream(fileName, FileMode.Open))
                using (var decompressor = new DeflateStream(fs, CompressionMode.Decompress, leaveOpen: true))
                {
                    ReadSaveData(decompressor);
                }

                // Ensure character model matches loaded UI state
                if (FCharacter == null)
                    FCharacter = new CharacterData();
                SyncCharacterFromUI();
                MarkUiDirty();

                StartTimer();
                TriggerAutosizes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading game: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartTimer()
        {
            if (!Timer1.Enabled)
            {
                FLastTick = (ulong)Environment.TickCount64;
            }
            Timer1.Enabled = true;
        }

        private void TriggerAutosizes()
        {
            this.Refresh();
        }


        private void CashIn_Click(object? sender, EventArgs e)
        {
            // CHEATS模式下的CashIn功能
            WinEquip();
            WinItem();
            WinSpell();
            WinStat();
            Add(Inventory, "Gold", random.Next(100));
        }

        private void Button1_Click(object? sender, EventArgs e)
        {
            // CHEATS模式下的LevelUp功能
            LevelUp();
        }

        private void FinishQuest_Click(object? sender, EventArgs e)
        {
            // CHEATS模式下的完成任务功能
            QuestBar.Value = QuestBar.Maximum;
            TaskBar.Value = TaskBar.Maximum;
        }

        private void CheatPlot_Click(object? sender, EventArgs e)
        {
            // CHEATS模式下的完成剧情功能
            PlotBar.Value = PlotBar.Maximum;
            TaskBar.Value = TaskBar.Maximum;
        }

        private void Button3_Click(object? sender, EventArgs e)
        {
            // SpeedButton1Click 功能：启动新游戏
            StartNewGame();
        }
        
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.WindowState == FormWindowState.Minimized && FMinToTray)
            {
                MinimizeIt();
            }
        }
        
        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (Timer1.Enabled)
            {
                Timer1.Stop();
                if (FTrayIcon != null)
                    FTrayIcon.Visible = false;
                
                if (SaveGame())
                {
                    if (FReportSave)
                    {
                        MessageBox.Show("Game saved as " + GameSaveName(), "Save Successful", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            FReportSave = true;
        }

        private void MinimizeIt()
        {
            if (!FMinToTray) return;
            if (FTrayIcon == null) return;
            
            FTrayIcon.Text = this.Text;
            FTrayIcon.Icon = this.Icon;
            FTrayIcon.Visible = true;
            this.Hide();
        }

        private void RestoreIt()
        {
            if (FTrayIcon != null)
                FTrayIcon.Visible = false;
            
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.BringToFront();
        }

        /// <summary>
        /// 快捷键处理 - 对应 Delphi 的 FormKeyDown
        /// </summary>
        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            // Ctrl+Shift+C: 显示/隐藏作弊面板
            if (e.Control && e.Shift && e.KeyCode == Keys.C)
            {
                if (FCheats == null)
                {
                    FCheats = new CheatsForm(this);
                    // 设置位置：右上角
                    FCheats.StartPosition = FormStartPosition.Manual;
                    FCheats.Location = new Point(
                        this.Right - FCheats.Width - 10,
                        this.Top + 10
                    );
                }
                FCheats.Visible = !FCheats.Visible;
                if (FCheats.Visible)
                    FCheats.BringToFront();
                e.SuppressKeyPress = true;
                return;
            }

            // Ctrl+A: 显示角色表
            if (e.Control && e.KeyCode == Keys.A)
            {
                ShowCharSheet();
                e.SuppressKeyPress = true;
                return;
            }

            // 以下功能需要在线模式 (GetPasskey > 0)
            if (GetPasskey() == 0) return;

            // Ctrl+B: 炫耀
            if (e.Control && e.KeyCode == Keys.B)
            {
                Brag('b');
                Navigate(GetHostAddr() + "name=" + UrlEncode(GetCharacterName()));
                e.SuppressKeyPress = true;
                return;
            }

            // Ctrl+M: 设置座右铭
            if (e.Control && e.KeyCode == Keys.M)
            {
                string motto = Microsoft.VisualBasic.Interaction.InputBox(
                    "Declare your motto!", "Progress Quest", GetMotto());
                SetMotto(motto);
                Brag('m');
                Navigate(GetHostAddr() + "name=" + UrlEncode(GetCharacterName()));
                e.SuppressKeyPress = true;
                return;
            }

            // Ctrl+G: 加入公会
            if (e.Control && e.KeyCode == Keys.G)
            {
                string guild = Microsoft.VisualBasic.Interaction.InputBox(
                    "Choose a guild.\n\nMake sure you understand the guild rules before you join one. " +
                    "To learn more about guilds, visit http://progressquest.com/guilds.php", 
                    "Progress Quest", GetGuild());
                SetGuild(guild);
                Guildify();
                e.SuppressKeyPress = true;
                return;
            }
        }

        /// <summary>
        /// 显示角色表 - 对应 Delphi 的 ShowMessage(CharSheet)
        /// </summary>
        private void ShowCharSheet()
        {
            string charSheet = GenerateCharSheet();
            MessageBox.Show(charSheet, "Character Sheet", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// 生成角色表文本
        /// </summary>
        private string GenerateCharSheet()
        {
            StringBuilder sb = new StringBuilder();
            if (FCharacter != null)
            {
                sb.AppendLine($"Name: {FCharacter.Name}");
                sb.AppendLine($"Race: {FCharacter.Race}");
                sb.AppendLine($"Class: {FCharacter.Klass}");
                sb.AppendLine($"Level: {FCharacter.Level}");
                sb.AppendLine($"Guild: {FCharacter.Guild}");
                sb.AppendLine($"Motto: {FCharacter.Motto}");
                sb.AppendLine();
                sb.AppendLine("Stats:");
                foreach (var stat in FCharacter.Stats)
                {
                    sb.AppendLine($"  {stat.Key}: {stat.Value}");
                }
                sb.AppendLine();
                sb.AppendLine($"HP: {FCharacter.HitPoints}/{FCharacter.HitPointsMax}");
                sb.AppendLine($"MP: {FCharacter.MagicPoints}/{FCharacter.MagicPointsMax}");
                sb.AppendLine($"EXP: {FCharacter.Experience}");
                sb.AppendLine($"Gold: {FCharacter.Gold}");
            }
            return sb.ToString();
        }

        // ==================== 作弊功能 ====================

        /// <summary>
        /// 作弊：升级
        /// </summary>
        public void CheatLevelUp()
        {
            LevelUp();
        }

        /// <summary>
        /// 作弊：完成任务
        /// </summary>
        public void CheatFinishQuest()
        {
            QuestBar.Value = QuestBar.Maximum;
            TaskBar.Value = TaskBar.Maximum;
        }

        /// <summary>
        /// 作弊：完成剧情
        /// </summary>
        public void CheatFinishPlot()
        {
            PlotBar.Value = PlotBar.Maximum;
            TaskBar.Value = TaskBar.Maximum;
        }

        /// <summary>
        /// 作弊：添加金币
        /// </summary>
        public void CheatAddGold()
        {
            FGold += 1000;
            UpdateStatusLabels();
            MarkUiDirty();
        }

        // ==================== 在线功能辅助方法 ====================

        public int GetPasskey()
        {
            return FPasskey;
        }

        public void SetPasskey(int value)
        {
            FPasskey = value;
            if (FCharacter != null)
                FCharacter.Passkey = value;
        }

        public string GetHostName()
        {
            return FHostName;
        }

        public void SetHostName(string value)
        {
            FHostName = value;
            if (FCharacter != null)
                FCharacter.HostName = value;
        }

        public string GetHostAddr()
        {
            return FHostAddr;
        }

        public void SetHostAddr(string value)
        {
            FHostAddr = value;
            if (FCharacter != null)
                FCharacter.HostAddr = value;
        }

        public string GetMotto()
        {
            return FMotto;
        }

        public void SetMotto(string value)
        {
            FMotto = value;
            if (FCharacter != null)
                FCharacter.Motto = value;
        }

        public string GetGuild()
        {
            return FGuild;
        }

        public void SetGuild(string value)
        {
            FGuild = value;
            if (FCharacter != null)
                FCharacter.Guild = value;
        }

        public string GetLogin()
        {
            return FLogin;
        }

        public void SetLogin(string value)
        {
            FLogin = value;
            if (FCharacter != null)
                FCharacter.Login = value;
        }

        public string GetPassword()
        {
            return FPassword;
        }

        public void SetPassword(string value)
        {
            FPassword = value;
            if (FCharacter != null)
                FCharacter.Password = value;
        }

        public string GetCharacterName()
        {
            return FCharacter?.Name ?? "";
        }

        /// <summary>
        /// URL 编码 - 对应 Delphi 的 UrlEncode
        /// </summary>
        public static string UrlEncode(string s)
        {
            if (string.IsNullOrEmpty(s))
                return s;
            
            StringBuilder result = new StringBuilder();
            foreach (char c in s)
            {
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || 
                    (c >= '0' && c <= '9') || c == '-' || c == '_' || c == '.')
                {
                    result.Append(c);
                }
                else if (c == ' ')
                {
                    result.Append('+');
                }
                else
                {
                    result.Append('%');
                    result.Append(((int)c).ToString("X2"));
                }
            }
            return result.ToString();
        }

        /// <summary>
        /// 打开浏览器导航到 URL
        /// </summary>
        /// <summary>
        /// 炫耀功能 - 提交到服务器
        /// </summary>
        private void Brag(char trigger)
        {
            // TODO: 实现在线炫耀功能
            // 参考 Delphi 版本：构建 URL 并调用 DownloadString
        }

        /// <summary>
        /// 公会化 - 应用公会效果
        /// </summary>
        private void Guildify()
        {
            // TODO: 实现公会效果
        }
    }
}