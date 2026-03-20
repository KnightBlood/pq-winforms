using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace progressquest
{
    /// <summary>
    /// 游戏引擎 - 管理游戏逻辑、角色进度、任务队列等
    /// 对应 Delphi 版本 Main.pas 中的所有游戏逻辑
    /// </summary>
    public class GameEngine
    {
        private Random random = new Random();
        public CharacterData Character { get; set; }
        public GameConfig Config { get; set; }

        // 任务队列和状态
        public Queue<TaskItem> TaskQueue { get; set; } = new Queue<TaskItem>();
        public string CurrentTask { get; set; } = "";
        public string CurrentQuest { get; set; } = "";
        public int CurrentTaskDuration { get; set; } = 0;

        public GameEngine(CharacterData character, GameConfig config)
        {
            Character = character;
            Config = config;
        }

        /// <summary>
        /// 将任务添加到队列（对应 Q() 函数）
        /// </summary>
        public void QueueTask(string type, int duration, string description)
        {
            TaskQueue.Enqueue(new TaskItem
            {
                Type = type,  // "task" 或 "plot"
                Duration = duration,
                Description = description
            });
        }

        /// <summary>
        /// 处理当前任务完成，执行下一个任务（对应 Dequeue() 函数）
        /// </summary>
        public void ProcessTaskCompletion()
        {
            if (TaskQueue.Count == 0)
            {
                GenerateNextTask();
                return;
            }

            var nextTask = TaskQueue.Dequeue();
            ApplyTask(nextTask);
        }

        private void ApplyTask(TaskItem task)
        {
            CurrentTask = task.Description;
            CurrentTaskDuration = task.Duration;

            if (task.Type == "plot")
            {
                Character.PlotProgress = 0;
                Character.PlotProgressMax = task.Duration;
            }
            else if (task.Type == "task")
            {
                Character.TaskProgress = 0;
                Character.TaskProgressMax = task.Duration;
            }
        }

        /// <summary>
        /// 自动生成下一个任务（战斗、购买装备、前往市场等）
        /// 对应 Delphi 版本的复杂 Dequeue 逻辑
        /// </summary>
        private void GenerateNextTask()
        {
            int encumbranceRatio = Character.EncumbranceProgress / Math.Max(1, Character.EncumbranceMax);

            if (encumbranceRatio >= 100)
            {
                // 去市场卖掉装备
                QueueTask("task", 4000, "Heading to market to sell loot");
                CurrentTask = "market";
            }
            else if (GetGoldCount() > GetEquipmentPrice())
            {
                // 购买装备
                QueueTask("task", 5000, "Negotiating purchase of better equipment");
                CurrentTask = "buying";
            }
            else
            {
                // 去战场击杀怪物
                int level = Character.Level;
                string monsterDesc = GenerateMonsterTask(ref level);
                int taskDuration = (2 * Character.Level * level * 1000) / Math.Max(1, level);
                QueueTask("task", taskDuration, $"Executing {monsterDesc}");
            }
        }

        /// <summary>
        /// 角色升级逻辑
        /// </summary>
        public void LevelUp()
        {
            Character.Level++;
            Character.HitPointsMax += 2 + random.Next(4);
            Character.MagicPointsMax += random.Next(3);
            Character.HitPoints = Character.HitPointsMax;
            Character.MagicPoints = Character.MagicPointsMax;

            // 增加属性
            int statIncrease = 1 + random.Next(3);
            string[] statNames = { "STR", "CON", "DEX", "INT", "WIS", "CHA" };
            foreach (var stat in statNames)
            {
                if (Character.Stats.ContainsKey(stat))
                {
                    Character.Stats[stat] += statIncrease;
                }
            }

            // 获得新法术
            WinSpell();

            // 重置经验计数
            Character.Experience = 0;
        }

        /// <summary>
        /// 获得装备
        /// </summary>
        public void WinEquip()
        {
            int price = GetEquipmentPrice();
            var armor = Pick(Config.Armors);
            var weapon = Pick(Config.Weapons);
            var shield = Pick(Config.Shields);

            Character.Equips.Clear();
            Character.Equips.Add($"Weapon: {weapon}");
            Character.Equips.Add($"Shield: {shield}");
            Character.Equips.Add($"Armor: {armor}");

            AddInventoryItem("Gold", -price);
        }

        /// <summary>
        /// 获得法术
        /// </summary>
        public void WinSpell()
        {
            var spell = Pick(Config.Spells);
            var existing = Character.Spells.FirstOrDefault(s => s.Name == spell);
            if (existing == null)
            {
                Character.Spells.Add(new SpellEntry { Name = spell, Level = "I" });
            }
        }

        /// <summary>
        /// 获得物品
        /// </summary>
        public void WinItem()
        {
            string item;
            if (Odds(1, 3))
            {
                item = GenerateSpecialItem();
            }
            else if (Odds(2, 5))
            {
                item = GenerateInterestingItem();
            }
            else
            {
                item = GenerateBoringItem();
            }

            AddInventoryItem(item, 1);
        }

        /// <summary>
        /// 生成特殊物品
        /// </summary>
        private string GenerateSpecialItem()
        {
            var specials = Config.Specials;
            if (specials.Count == 0) return "magical item";

            var special = Pick(specials);
            var attrib = Pick(Config.ItemAttrib);
            return $"{special} of {attrib}";
        }

        /// <summary>
        /// 生成有趣的物品
        /// </summary>
        private string GenerateInterestingItem()
        {
            var interesting = new List<string>
            {
                "Dragon Scale", "Phoenix Feather", "Unicorn Horn",
                "Mithril Plate", "Adamantite Ore", "Enchanted Gem"
            };
            return Pick(interesting);
        }

        /// <summary>
        /// 生成无聊的物品
        /// </summary>
        private string GenerateBoringItem()
        {
            var boring = Config.BoringItems;
            if (boring.Count == 0) return "item";
            return Pick(boring);
        }

        /// <summary>
        /// 生成怪物描述（对应 Delphi 的 MonsterTask 函数）
        /// </summary>
        private string GenerateMonsterTask(ref int level)
        {
            // 调整等级
            for (int i = level; i >= 1; i--)
            {
                if (Odds(2, 5))
                {
                    level += RandSign();
                }
            }

            if (level < 1) level = 1;

            string monster = PickMonsterByLevel(level);
            string result = ApplyModifiers(monster, level);

            return Indefinite(result, 1);
        }

        /// <summary>
        /// 根据等级选择怪物
        /// </summary>
        private string PickMonsterByLevel(int targetLevel)
        {
            var monsters = Config.Monsters;
            if (monsters.Count == 0) return "goblin";

            string best = monsters[0];
            int bestDiff = Math.Abs(targetLevel - ExtractLevel(best));

            for (int i = 0; i < 5 && i < monsters.Count; i++)
            {
                int idx = random.Next(monsters.Count);
                string candidate = monsters[idx];
                int diff = Math.Abs(targetLevel - ExtractLevel(candidate));
                if (diff < bestDiff)
                {
                    best = candidate;
                    bestDiff = diff;
                }
            }

            return best;
        }

        /// <summary>
        /// 从怪物描述中提取等级
        /// 格式：怪物名|等级|特殊属性
        /// </summary>
        private int ExtractLevel(string monsterDesc)
        {
            var parts = monsterDesc.Split('|');
            if (parts.Length > 1 && int.TryParse(parts[1], out int level))
            {
                return level;
            }
            return 1;
        }

        /// <summary>
        /// 对怪物应用等级修改器（变大、变小、变弱等）
        /// </summary>
        private string ApplyModifiers(string monster, int levelDiff)
        {
            string baseMonster = monster.Split('|')[0];

            if (levelDiff <= -10)
                return "imaginary " + baseMonster;

            if (levelDiff < -5)
                return "sick " + baseMonster;

            if (levelDiff > 10)
                return "messianic " + baseMonster;

            if (levelDiff > 5)
                return "giant " + baseMonster;

            if (levelDiff > 0)
                return "mighty " + baseMonster;

            return baseMonster;
        }

        /// <summary>
        /// 增加库存物品数量
        /// </summary>
        public void AddInventoryItem(string itemName, int quantity)
        {
            var existing = Character.InventoryItems.FirstOrDefault(x => x.Name == itemName);
            if (existing.Name != null)
            {
                // 移除旧项目，添加更新的
                Character.InventoryItems.Remove(existing);
                Character.InventoryItems.Add((itemName, existing.Quantity + quantity));
            }
            else
            {
                Character.InventoryItems.Add((itemName, quantity));
            }
        }

        /// <summary>
        /// 获取金币数量
        /// </summary>
        public int GetGoldCount()
        {
            var gold = Character.InventoryItems.FirstOrDefault(x => x.Name == "Gold");
            return gold.Quantity;
        }

        /// <summary>
        /// 获取装备价格（基于等级）
        /// </summary>
        public int GetEquipmentPrice()
        {
            return 5 * Character.Level * Character.Level + 10 * Character.Level + 20;
        }

        // ===== 工具函数（直接从 Delphi 版本翻译）=====

        private bool Odds(int chance, int outOf)
        {
            return random.Next(outOf) < chance;
        }

        private int RandSign()
        {
            return (random.Next(2) * 2) - 1;
        }

        private string Pick(List<string> list)
        {
            if (list.Count == 0) return "";
            return list[random.Next(list.Count)];
        }

        private string PickLow(List<string> list)
        {
            if (list.Count == 0) return "";
            int idx1 = random.Next(list.Count);
            int idx2 = random.Next(list.Count);
            return list[Math.Min(idx1, idx2)];
        }

        private bool Ends(string s, string ending)
        {
            return s.EndsWith(ending, StringComparison.OrdinalIgnoreCase);
        }

        private string Plural(string word)
        {
            if (Ends(word, "y"))
                return word.Substring(0, word.Length - 1) + "ies";
            if (Ends(word, "us"))
                return word.Substring(0, word.Length - 2) + "i";
            if (Ends(word, "ch") || Ends(word, "x") || Ends(word, "s"))
                return word + "es";
            if (Ends(word, "f"))
                return word.Substring(0, word.Length - 1) + "ves";
            return word + "s";
        }

        private string Indefinite(string noun, int qty)
        {
            if (qty == 1)
            {
                char firstChar = noun[0];
                if ("AEIOUaeiou".Contains(firstChar))
                    return "an " + noun;
                else
                    return "a " + noun;
            }
            else
            {
                return qty + " " + Plural(noun);
            }
        }

        private string Definite(string noun, int qty)
        {
            if (qty > 1)
                noun = Plural(noun);
            return "the " + noun;
        }

        public class TaskItem
        {
            public string Type { get; set; } = "";
            public int Duration { get; set; }
            public string Description { get; set; } = "";
        }
    }
}
