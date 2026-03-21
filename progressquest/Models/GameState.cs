using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace progressquest.Models
{
    /// <summary>
    /// 游戏状态管理 - 实现 INotifyPropertyChanged 支持 WPF 绑定
    /// </summary>
    public class GameState : INotifyPropertyChanged
    {
        // 角色属性
        private string name = "";
        private string race = "";
        private string klass = "";
        private int level = 1;
        private int passkey;

        // 属性值
        private Dictionary<string, int> stats = new();
        
        // 装备
        private List<EquipEntry> equips = new();
        
        // 背包
        private List<InventoryEntry> inventory = new();
        
        // 技能
        private List<SpellEntry> spells = new();
        
        // 任务
        private List<QuestEntry> quests = new();
        
        // 剧情
        private List<PlotEntry> plots = new();

        // 进度条
        private int expPos;
        private int expMax = 100;
        private int questPos;
        private int questMax = 100;
        private int plotPos;
        private int plotMax = 26;
        private int taskPos;
        private int taskMax = 1;

        // 任务状态
        private string taskCaption = "";
        private string taskDisplay = "";
        private string questMonster = "";
        private int questMonsterTag;
        private List<string> taskQueue = new();

        // 多人游戏
        private string hostName = "";
        private string hostAddr = "";
        private string login = "";
        private string password = "";
        private string motto = "";
        private string guild = "";

        // 其他
        private int bestEquipIdx;
        private int gameStyle = 3;

        #region Properties

        public string Name
        {
            get => name;
            set { name = value; OnPropertyChanged(); }
        }

        public string Race
        {
            get => race;
            set { race = value; OnPropertyChanged(); }
        }

        public string Class
        {
            get => klass;
            set { klass = value; OnPropertyChanged(); }
        }

        public int Level
        {
            get => level;
            set { level = value; OnPropertyChanged(); }
        }

        // 属性值快捷访问
        public int STR { get => GetStat("STR"); set => SetStat("STR", value); }
        public int CON { get => GetStat("CON"); set => SetStat("CON", value); }
        public int DEX { get => GetStat("DEX"); set => SetStat("DEX", value); }
        public int INT { get => GetStat("INT"); set => SetStat("INT", value); }
        public int WIS { get => GetStat("WIS"); set => SetStat("WIS", value); }
        public int CHA { get => GetStat("CHA"); set => SetStat("CHA", value); }
        public int HPMax { get => GetStat("HP Max"); set => SetStat("HP Max", value); }
        public int MPMax { get => GetStat("MP Max"); set => SetStat("MP Max", value); }

        public int Passkey
        {
            get => passkey;
            set { passkey = value; OnPropertyChanged(); }
        }

        public Dictionary<string, int> Stats
        {
            get => stats;
            set { stats = value; OnPropertyChanged(); }
        }

        public List<EquipEntry> Equips
        {
            get => equips;
            set { equips = value; OnPropertyChanged(); }
        }

        public List<InventoryEntry> Inventory
        {
            get => inventory;
            set { inventory = value; OnPropertyChanged(); }
        }

        public List<SpellEntry> Spells
        {
            get => spells;
            set { spells = value; OnPropertyChanged(); }
        }

        public List<QuestEntry> Quests
        {
            get => quests;
            set { quests = value; OnPropertyChanged(); }
        }

        public List<PlotEntry> Plots
        {
            get => plots;
            set { plots = value; OnPropertyChanged(); }
        }

        public int ExpPos
        {
            get => expPos;
            set { expPos = value; OnPropertyChanged(); }
        }

        public int ExpMax
        {
            get => expMax;
            set { expMax = value; OnPropertyChanged(); }
        }

        public int QuestPos
        {
            get => questPos;
            set { questPos = value; OnPropertyChanged(); }
        }

        public int QuestMax
        {
            get => questMax;
            set { questMax = value; OnPropertyChanged(); }
        }

        public int PlotPos
        {
            get => plotPos;
            set { plotPos = value; OnPropertyChanged(); }
        }

        public int PlotMax
        {
            get => plotMax;
            set { plotMax = value; OnPropertyChanged(); }
        }

        public int TaskPos
        {
            get => taskPos;
            set { taskPos = value; OnPropertyChanged(); }
        }

        public int TaskMax
        {
            get => taskMax;
            set { taskMax = value; OnPropertyChanged(); }
        }

        public string TaskCaption
        {
            get => taskCaption;
            set { taskCaption = value; OnPropertyChanged(); }
        }

        public string TaskDisplay
        {
            get => taskDisplay;
            set { taskDisplay = value; OnPropertyChanged(); }
        }

        public string QuestMonster
        {
            get => questMonster;
            set { questMonster = value; OnPropertyChanged(); }
        }

        public int QuestMonsterTag
        {
            get => questMonsterTag;
            set { questMonsterTag = value; OnPropertyChanged(); }
        }

        public List<string> TaskQueue
        {
            get => taskQueue;
            set { taskQueue = value; OnPropertyChanged(); }
        }

        public string HostName
        {
            get => hostName;
            set { hostName = value; OnPropertyChanged(); }
        }

        public string HostAddr
        {
            get => hostAddr;
            set { hostAddr = value; OnPropertyChanged(); }
        }

        public string Login
        {
            get => login;
            set { login = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => password;
            set { password = value; OnPropertyChanged(); }
        }

        public string Motto
        {
            get => motto;
            set { motto = value; OnPropertyChanged(); }
        }

        public string Guild
        {
            get => guild;
            set { guild = value; OnPropertyChanged(); }
        }

        public int BestEquipIdx
        {
            get => bestEquipIdx;
            set { bestEquipIdx = value; OnPropertyChanged(); }
        }

        public int GameStyle
        {
            get => gameStyle;
            set { gameStyle = value; OnPropertyChanged(); }
        }

        #endregion

        #region Helper Methods

        public int GetStat(string statName)
        {
            return stats.TryGetValue(statName, out var value) ? value : 0;
        }

        public void SetStat(string statName, int value)
        {
            stats[statName] = value;
            OnPropertyChanged(nameof(Stats));
        }

        public void AddToStat(string statName, int delta)
        {
            if (!stats.ContainsKey(statName))
                stats[statName] = 0;
            stats[statName] += delta;
            OnPropertyChanged(nameof(Stats));
        }

        // WinForms 兼容方法
        public string traitName => Name;
        public string traitRace => Race;
        public string traitKlass => Class;

        public int GetEncumbrance()
        {
            // TODO: Calculate encumbrance based on inventory and STR
            return Inventory.Count;
        }

        public void ResetQuest()
        {
            QuestPos = 0;
            QuestMonster = "";
            QuestMonsterTag = 0;
        }

        #endregion

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    #region Data Entry Classes

    public class EquipEntry
    {
        public string Slot { get; set; } = "";
        public string Item { get; set; } = "";
    }

    public class InventoryEntry
    {
        public string Name { get; set; } = "";
        public int Quantity { get; set; }
    }

    public class SpellEntry
    {
        public string Name { get; set; } = "";
        public string Level { get; set; } = "I"; // 罗马数字
    }

    public class QuestEntry
    {
        public string Name { get; set; } = "";
        public bool Completed { get; set; }
        
        public override string ToString()
        {
            return Name;
        }
    }

    public class PlotEntry
    {
        public string Name { get; set; } = "";
        public bool Completed { get; set; }
        
        public override string ToString()
        {
            return Name;
        }
    }

    #endregion
}
