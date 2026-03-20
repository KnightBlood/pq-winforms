using System.Collections.Generic;
using System.Linq;

namespace progressquest
{
    /// <summary>
    /// 法术条目 - 包含名称和等级
    /// </summary>
    public class SpellEntry
    {
        public string Name { get; set; } = "";
        public string Level { get; set; } = "";
    }
    
    /// <summary>
    /// 角色数据模型 - 对应 Delphi 版本中通过 ListView 存储的角色信息
    /// </summary>
    public class CharacterData
    {
        // ===== 基本信息 =====
        public string Name { get; set; } = "";
        public string Race { get; set; } = "";
        public string Klass { get; set; } = "";
        public int Level { get; set; } = 1;

        // ===== 属性 (Abilities) =====
        public Dictionary<string, int> Stats { get; set; } = new Dictionary<string, int>
        {
            { "STR", 10 },
            { "CON", 10 },
            { "DEX", 10 },
            { "INT", 10 },
            { "WIS", 10 },
            { "CHA", 10 }
        };

        // ===== 资源/进度 =====
        public int Gold { get; set; } = 0;
        public int HitPoints { get; set; } = 10;
        public int HitPointsMax { get; set; } = 10;
        public int MagicPoints { get; set; } = 5;
        public int MagicPointsMax { get; set; } = 5;
        public long Experience { get; set; } = 0;

        // ===== 任务与剧情进度（用于保存/加载） =====
        public List<string> Equips { get; set; } = new List<string>();
        public List<SpellEntry> Spells { get; set; } = new List<SpellEntry>();
        public List<string> Inventory { get; set; } = new List<string>();
        public List<(string Name, int Quantity)> InventoryItems { get; set; } = new List<(string, int)>();
        public List<string> Quests { get; set; } = new List<string>();
        public List<string> Plots { get; set; } = new List<string>();
        public List<bool> PlotCompleted { get; set; } = new List<bool>();
        public List<bool> QuestCompleted { get; set; } = new List<bool>();

        // ===== 游戏状态/临时变量 =====
        public int QuestProgress { get; set; } = 0;
        public int QuestProgressMax { get; set; } = 100;
        public int PlotProgress { get; set; } = 0;
        public int PlotProgressMax { get; set; } = 100;
        public int TaskProgress { get; set; } = 0;
        public int TaskProgressMax { get; set; } = 100;
        public int EncumbranceProgress { get; set; } = 0;
        public int EncumbranceMax { get; set; } = 100;

        // ===== 网络/服务器相关 =====
        public int Passkey { get; set; } = 0;
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string HostName { get; set; } = "";
        public string HostAddr { get; set; } = "";
        public string Motto { get; set; } = "";
        public string Guild { get; set; } = "";

        // ===== 游戏进行时间戳（用于计算进度） =====
        public ulong LastTickCount { get; set; } = 0;

        /// <summary>
        /// 创建一个默认角色副本
        /// </summary>
        public CharacterData Clone()
        {
            return new CharacterData
            {
                Name = this.Name,
                Race = this.Race,
                Klass = this.Klass,
                Level = this.Level,
                Stats = new Dictionary<string, int>(this.Stats),
                Gold = this.Gold,
                HitPoints = this.HitPoints,
                HitPointsMax = this.HitPointsMax,
                MagicPoints = this.MagicPoints,
                MagicPointsMax = this.MagicPointsMax,
                Experience = this.Experience,
                Equips = new List<string>(this.Equips),
                Spells = this.Spells.Select(s => new SpellEntry { Name = s.Name, Level = s.Level }).ToList(),
                Inventory = new List<string>(this.Inventory),
                InventoryItems = new List<(string, int)>(this.InventoryItems),
                Quests = new List<string>(this.Quests),
                Plots = new List<string>(this.Plots),
                PlotCompleted = new List<bool>(this.PlotCompleted),
                QuestCompleted = new List<bool>(this.QuestCompleted),
                QuestProgress = this.QuestProgress,
                QuestProgressMax = this.QuestProgressMax,
                PlotProgress = this.PlotProgress,
                PlotProgressMax = this.PlotProgressMax,
                TaskProgress = this.TaskProgress,
                TaskProgressMax = this.TaskProgressMax,
                EncumbranceProgress = this.EncumbranceProgress,
                EncumbranceMax = this.EncumbranceMax,
                Passkey = this.Passkey,
                Login = this.Login,
                Password = this.Password,
                HostName = this.HostName,
                HostAddr = this.HostAddr,
                Motto = this.Motto,
                Guild = this.Guild,
                LastTickCount = this.LastTickCount
            };
        }

        /// <summary>
        /// 验证属性点总和（用于游戏开始时的初始化）
        /// </summary>
        public int GetStatTotal()
        {
            return Stats.Values.Sum();
        }
    }
}
