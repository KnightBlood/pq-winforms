using System.Collections.Generic;

namespace progressquest.Models
{
    /// <summary>
    /// 存档数据结构 - 用于序列化/反序列化
    /// 对应 DelphiSaveParser.swift 中的 SaveData 结构
    /// </summary>
    public class SaveData
    {
        // Traits
        public string name { get; set; } = "";
        public string race { get; set; } = "";
        public string klass { get; set; } = "";
        public int level { get; set; } = 1;
        public int passkey { get; set; }

        // Stats
        public Dictionary<string, int> stats { get; set; } = new();

        // Experience
        public int expPos { get; set; }
        public int expMax { get; set; } = 100;

        // Spells
        public List<SpellData> spells { get; set; } = new();

        // Equipment
        public List<EquipData> equips { get; set; } = new();
        public int bestEquipIdx { get; set; }

        // Inventory
        public List<InventoryData> inventory { get; set; } = new();

        // Quests
        public List<QuestData> quests { get; set; } = new();
        public int questPos { get; set; }
        public int questMax { get; set; } = 100;

        // Plots
        public List<PlotData> plots { get; set; } = new();
        public int plotPos { get; set; }
        public int plotMax { get; set; } = 26;

        // Task state
        public string taskCaption { get; set; } = "";
        public int taskPos { get; set; }
        public int taskMax { get; set; } = 1;
        public string taskDisplay { get; set; } = "";

        // Quest monster
        public string questMonster { get; set; } = "";
        public int questMonsterTag { get; set; }

        // Task queue
        public List<string> taskQueue { get; set; } = new();

        // Game style
        public int gameStyle { get; set; } = 3;

        // Multiplayer
        public string hostName { get; set; } = "";
        public string hostAddr { get; set; } = "";
        public string login { get; set; } = "";
        public string password { get; set; } = "";
        public string motto { get; set; } = "";
        public string guild { get; set; } = "";
    }

    public class SpellData
    {
        public string name { get; set; } = "";
        public string level { get; set; } = "I";
    }

    public class EquipData
    {
        public string slot { get; set; } = "";
        public string item { get; set; } = "";
    }

    public class InventoryData
    {
        public string name { get; set; } = "";
        public int qty { get; set; }
    }

    public class QuestData
    {
        public string name { get; set; } = "";
        public bool completed { get; set; }
    }

    public class PlotData
    {
        public string name { get; set; } = "";
        public bool completed { get; set; }
    }
}
