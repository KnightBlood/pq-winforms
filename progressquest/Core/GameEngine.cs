using System;
using System.Collections.Generic;
using progressquest.Models;
using static progressquest.Core.Utilities;

namespace progressquest.Core
{
    /// <summary>
    /// 游戏引擎 - 核心游戏逻辑
    /// </summary>
    public class GameEngine
    {
        private readonly GameState state;
        private readonly Random random = new Random();

        // 内部状态变量
        private string fTask = "";
        private string fQuest = "";
        private int fQuestTag = 0;
        private List<string> taskQueue = new List<string>();

        public GameEngine(GameState state)
        {
            this.state = state;
        }

        #region 任务系统

        /// <summary>
        /// 添加任务到队列
        /// </summary>
        public void Q(string task)
        {
            taskQueue.Add(task);
            Dequeue();
        }

        /// <summary>
        /// 处理任务队列
        /// </summary>
        public void Dequeue()
        {
            while (IsTaskDone())
            {
                if (fTask.StartsWith("kill|"))
                {
                    var parts = fTask.Split('|');
                    if (parts.Length > 3 && parts[3] == "*")
                    {
                        WinItem();
                    }
                    else if (parts.Length > 1)
                    {
                        AddInventory(parts[1].ToLower() + " " + ProperCase(parts.Length > 2 ? parts[2] : ""), 1);
                    }
                }
                else if (fTask == "buying")
                {
                    AddInventory("Gold", -EquipPrice());
                    WinEquip();
                }
                else if (fTask == "market" || fTask == "sell")
                {
                    if (fTask == "sell")
                    {
                        if (state.Inventory.Count > 1)
                        {
                            var item = state.Inventory[1];
                            int price = item.Quantity * state.Level;
                            if (item.Name.Contains(" of "))
                                price *= (1 + RandomLow(10)) * (1 + RandomLow(state.Level));
                            
                            state.Inventory.RemoveAt(1);
                            AddInventory("Gold", price);
                        }
                    }

                    if (state.Inventory.Count > 1)
                    {
                        var item = state.Inventory[1];
                        Task($"Selling {Indefinite(item.Name, item.Quantity)}", 1000);
                        fTask = "sell";
                        break;
                    }
                }

                string oldTask = fTask;
                fTask = "";

                if (taskQueue.Count > 0)
                {
                    var queueItem = taskQueue[0];
                    var qparts = queueItem.Split('|');
                    string action = qparts[0];
                    int duration = int.Parse(qparts[1]);
                    string desc = qparts.Length > 2 ? qparts[2] : "";

                    if (action == "task" || action == "plot")
                    {
                        if (action == "plot")
                        {
                            CompleteAct();
                            desc = "Loading " + state.Plots[state.Plots.Count - 1].Name;
                        }
                        Task(desc, duration * 1000);
                        taskQueue.RemoveAt(0);
                    }
                    else
                    {
                        throw new Exception("Unknown queue action");
                    }
                }
                else if (GetEncumbrance() >= GetMaxEncumbrance())
                {
                    Task("Heading to market to sell loot", 4000);
                    fTask = "market";
                }
                else if (!oldTask.StartsWith("kill|") && oldTask != "heading")
                {
                    if (GetInventoryValue("Gold") > EquipPrice())
                    {
                        Task("Negotiating purchase of better equipment", 5000);
                        fTask = "buying";
                    }
                    else
                    {
                        Task("Heading to the killing fields", 4000);
                        fTask = "heading";
                    }
                }
                else
                {
                    int level = state.Level;
                    int originalLevel = level;
                    string monster = MonsterTask(ref level);
                    int duration = (2 * state.GameStyle * level * 1000) / Math.Max(originalLevel, 1);
                    Task($"Executing {monster}", duration);
                }
            }
        }

        /// <summary>
        /// 设置当前任务
        /// </summary>
        public void Task(string caption, int msec)
        {
            state.TaskCaption = caption;
            state.TaskDisplay = caption + "...";
            state.TaskPos = 0;
            state.TaskMax = msec;
        }

        /// <summary>
        /// 检查任务是否完成
        /// </summary>
        public bool IsTaskDone()
        {
            return state.TaskPos >= state.TaskMax;
        }

        #endregion

        #region 战斗和掉落

        /// <summary>
        /// 生成怪物任务
        /// </summary>
        public string MonsterTask(ref int level)
        {
            int originalLevel = level;
            
            for (int i = level; i >= 1; i--)
            {
                if (Odds(2, 5))
                    level += RandSign();
            }
            if (level < 1) level = 1;

            string monster;
            int monsterLevel;
            bool definite = false;

            if (Odds(1, 25))
            {
                // 使用 NPC
                monster = " " + Pick(GameData.Races);
                if (Odds(1, 2))
                    monster = "passing" + monster + " " + Pick(GameData.Klasses);
                else
                {
                    monster = LPick(GameData.Titles, 1) + " " + GenerateName() + " the" + monster;
                    definite = true;
                }
                monsterLevel = level;
                fQuest = $"{monster}|{level}|*";
            }
            else if (!string.IsNullOrEmpty(fQuest) && Odds(1, 4))
            {
                // 使用当前任务怪物
                var parts = fQuest.Split('|');
                monster = parts[0];
                monsterLevel = int.Parse(parts[1]);
            }
            else
            {
                // 随机选择怪物
                monster = Pick(GameData.Monsters);
                monsterLevel = int.Parse(Split(monster, 1));
                
                for (int i = 5; i > 0; i--)
                {
                    string m1 = Pick(GameData.Monsters);
                    int l1 = int.Parse(Split(m1, 1));
                    if (Math.Abs(level - l1) < Math.Abs(level - monsterLevel))
                    {
                        monster = m1;
                        monsterLevel = l1;
                    }
                    if (i > 0) i--;
                }
            }

            fTask = $"kill|{fQuest}";
            string result = Split(fQuest, 0);

            int qty = 1;
            if ((level - monsterLevel) > 10)
            {
                qty = (level + RandomLow(monsterLevel)) / Math.Max(monsterLevel, 1);
                if (qty < 1) qty = 1;
                level = level / qty;
            }

            if ((level - monsterLevel) <= -10)
            {
                result = "imaginary " + result;
            }
            else if ((level - monsterLevel) < -5)
            {
                int i = 10 + (level - monsterLevel);
                i = 5 - RandomLow(i + 1);
                result = Sick(i, Young((monsterLevel - level) - i, result));
            }
            else if ((level - monsterLevel) < 0 && random.Next(2) == 1)
            {
                result = Sick(level - monsterLevel, result);
            }
            else if ((level - monsterLevel) < 0)
            {
                result = Young(level - monsterLevel, result);
            }
            else if ((level - monsterLevel) >= 10)
            {
                result = "messianic " + result;
            }
            else if ((level - monsterLevel) > 5)
            {
                int i = 10 - (level - monsterLevel);
                i = 5 - RandomLow(i + 1);
                result = Big(i, Special((level - monsterLevel) - i, result));
            }
            else if ((level - monsterLevel) > 0 && random.Next(2) == 1)
            {
                result = Big(level - monsterLevel, result);
            }
            else if ((level - monsterLevel) > 0)
            {
                result = Special(level - monsterLevel, result);
            }

            level = level * qty;
            if (!definite)
                result = Indefinite(result, qty);

            return result;
        }

        /// <summary>
        /// 获得装备
        /// </summary>
        public void WinEquip()
        {
            int posn = random.Next(state.Equips.Count);
            state.BestEquipIdx = posn;

            string[] stuff;
            string[] better;
            string[] worse;

            if (posn == 0)
            {
                stuff = GameData.Weapons;
                better = GameData.OffenseAttrib;
                worse = GameData.OffenseBad;
            }
            else
            {
                better = GameData.DefenseAttrib;
                worse = GameData.DefenseBad;
                stuff = (posn == 1) ? GameData.Shields : GameData.Armors;
            }

            string name = LPick(stuff, state.Level);
            int qual = int.Parse(Split(name, 1));
            name = Split(name, 0);
            int plus = state.Level - qual;

            if (plus < 0)
                better = worse;

            int count = 0;
            while (count < 2 && plus != 0)
            {
                string modifier = Pick(better);
                int modQual = int.Parse(Split(modifier, 1));
                modifier = Split(modifier, 0);

                if (name.Contains(modifier))
                    break;
                if (Math.Abs(plus) < Math.Abs(modQual))
                    break;

                name = modifier + " " + name;
                plus -= modQual;
                count++;
            }

            if (plus != 0)
                name = plus + " " + name;
            if (plus > 0)
                name = "+" + name;

            state.Equips[posn].Item = name;
        }

        /// <summary>
        /// 获得技能
        /// </summary>
        public void WinSpell()
        {
            int maxSpells = Math.Min(state.WIS + state.Level, GameData.Spells.Length);
            string spell = LPick(GameData.Spells, Math.Min(state.WIS + state.Level, GameData.Spells.Length));
            
            // 查找是否已有该技能
            var existing = state.Spells.Find(s => s.Name == spell);
            if (existing != null)
            {
                existing.Level = IntToRoman(RomanToInt(existing.Level) + 1);
            }
            else
            {
                state.Spells.Add(new SpellEntry { Name = spell, Level = "I" });
            }
        }

        /// <summary>
        /// 获得属性点
        /// </summary>
        public void WinStat()
        {
            int i;
            if (Odds(1, 2))
            {
                i = random.Next(6); // STR, CON, DEX, INT, WIS, CHA
            }
            else
            {
                // 偏向最佳属性
                long total = 0;
                for (int j = 0; j < 6; j++)
                {
                    int val = state.GetStat(GetStatName(j));
                    total += val * val;
                }
                
                long t = (long)(random.NextDouble() * total);
                i = -1;
                while (t >= 0)
                {
                    i++;
                    int val = state.GetStat(GetStatName(i));
                    t -= val * val;
                }
                i = Math.Min(i, 5);
            }

            string statName = GetStatName(i);
            state.AddToStat(statName, 1);
        }

        /// <summary>
        /// 获得物品
        /// </summary>
        public void WinItem()
        {
            if (Math.Max(250, random.Next(999)) < state.Inventory.Count)
            {
                var item = Pick(state.Inventory);
                AddInventory(item.Name, 1);
            }
            else
            {
                AddInventory(SpecialItem(), 1);
            }
        }

        #endregion

        #region 任务和剧情完成

        /// <summary>
        /// 完成任务
        /// </summary>
        public void CompleteQuest()
        {
            state.QuestPos = 0;
            state.QuestMax = 50 + random.Next(100);

            if (state.Quests.Count > 0)
            {
                state.Quests[state.Quests.Count - 1].Completed = true;
                
                // 奖励
                switch (random.Next(4))
                {
                    case 0: WinSpell(); break;
                    case 1: WinEquip(); break;
                    case 2: WinStat(); break;
                    case 3: WinItem(); break;
                }
            }

            // 保持最多 99 个任务
            while (state.Quests.Count > 99)
                state.Quests.RemoveAt(0);

            // 生成新任务
            var newQuest = new QuestEntry();
            switch (random.Next(5))
            {
                case 0: // 消灭怪物
                    {
                        int level = state.Level;
                        int bestLevel = 0;
                        string bestMonster = "";
                        
                        for (int i = 0; i < 4; i++)
                        {
                            string m = Pick(GameData.Monsters);
                            int l = int.Parse(Split(m, 1));
                            if (i == 0 || Math.Abs(l - level) < Math.Abs(bestLevel - level))
                            {
                                bestMonster = m;
                                bestLevel = l;
                            }
                        }
                        
                        fQuest = bestMonster;
                        fQuestTag = Array.IndexOf(GameData.Monsters, bestMonster);
                        newQuest.Name = "Exterminate " + Definite(Split(fQuest, 0), 2);
                    }
                    break;

                case 1: // 寻找特殊物品
                    fQuest = InterestingItem();
                    newQuest.Name = "Seek " + Definite(fQuest, 1);
                    fQuest = "";
                    break;

                case 2: // 递送普通物品
                    fQuest = BoringItem();
                    newQuest.Name = "Deliver this " + fQuest;
                    fQuest = "";
                    break;

                case 3: // 获取普通物品
                    fQuest = BoringItem();
                    newQuest.Name = "Fetch me " + Indefinite(fQuest, 1);
                    fQuest = "";
                    break;

                case 4: // 安抚怪物
                    {
                        int level = state.Level;
                        int bestLevel = 0;
                        string bestMonster = "";
                        
                        for (int i = 0; i < 2; i++)
                        {
                            string m = Pick(GameData.Monsters);
                            int l = int.Parse(Split(m, 1));
                            if (i == 0 || Math.Abs(l - level) < Math.Abs(bestLevel - level))
                            {
                                bestMonster = m;
                                bestLevel = l;
                            }
                        }
                        
                        fQuest = bestMonster;
                        newQuest.Name = "Placate " + Definite(Split(fQuest, 0), 2);
                        fQuest = "";
                    }
                    break;
            }

            state.Quests.Add(newQuest);
        }

        /// <summary>
        /// 完成章节
        /// </summary>
        public void CompleteAct()
        {
            state.PlotPos = 0;
            
            if (state.Plots.Count > 0)
                state.Plots[state.Plots.Count - 1].Completed = true;

            state.PlotMax = 3600 * (1 + 5 * state.Plots.Count);

            var newPlot = new PlotEntry
            {
                Name = "Act " + IntToRoman(state.Plots.Count)
            };
            state.Plots.Add(newPlot);

            if (state.Plots.Count > 2)
                WinItem();
            if (state.Plots.Count > 3)
                WinEquip();
        }

        #endregion

        #region 升级系统

        /// <summary>
        /// 升级所需时间 (秒)
        /// </summary>
        public int LevelUpTime(int level)
        {
            // ~20 分钟 for level 1，指数增长
            return (int)((20.0 + Math.Pow(1.15, level)) * 60.0);
        }

        /// <summary>
        /// 升级
        /// </summary>
        public void LevelUp()
        {
            state.Level++;
            state.AddToStat("HP Max", state.CON / 3 + 1 + random.Next(4));
            state.AddToStat("MP Max", state.INT / 3 + 1 + random.Next(4));
            
            for (int i = 0; i < 2; i++)
                WinStat();
            
            WinSpell();

            state.ExpPos = 0;
            state.ExpMax = LevelUpTime(state.Level);
        }

        #endregion

        #region 辅助方法

        private string GetStatName(int index)
        {
            string[] names = { "STR", "CON", "DEX", "INT", "WIS", "CHA" };
            return names[Math.Min(index, names.Length - 1)];
        }

        private int GetEncumbrance()
        {
            int total = 0;
            foreach (var item in state.Inventory)
            {
                if (item.Name != "Gold")
                    total += item.Quantity;
            }
            return total;
        }

        private int GetMaxEncumbrance()
        {
            return 10 + state.STR;
        }

        private int GetInventoryValue(string name)
        {
            var item = state.Inventory.Find(i => i.Name == name);
            return item?.Quantity ?? 0;
        }

        private void AddInventory(string name, int qty)
        {
            var item = state.Inventory.Find(i => i.Name == name);
            if (item == null)
            {
                item = new InventoryEntry { Name = name, Quantity = 0 };
                state.Inventory.Add(item);
            }
            item.Quantity += qty;
            if (item.Quantity <= 0)
                state.Inventory.Remove(item);
        }

        private int EquipPrice()
        {
            return 5 * state.Level * state.Level + 10 * state.Level + 20;
        }

        private string LPick(string[] list, int goal)
        {
            string result = Pick(list);
            for (int i = 0; i < 5; i++)
            {
                string s = Pick(list);
                int best = int.TryParse(Split(result, 1), out var b1) ? b1 : 0;
                int b2 = int.TryParse(Split(s, 1), out var b3) ? b3 : 0;
                if (Math.Abs(goal - best) > Math.Abs(goal - b2))
                    result = s;
            }
            return result;
        }

        #endregion

        #region 物品名称生成

        private string SpecialItem()
        {
            return InterestingItem() + " of " + Pick(GameData.ItemOfs);
        }

        private string InterestingItem()
        {
            return Pick(GameData.ItemAttrib) + " " + Pick(GameData.Specials);
        }

        private string BoringItem()
        {
            return Pick(GameData.BoringItems);
        }

        #endregion

        #region 名称修饰

        private string Sick(int m, string s)
        {
            switch (m)
            {
                case -5:
                case 5: return "dead " + s;
                case -4:
                case 4: return "comatose " + s;
                case -3:
                case 3: return "crippled " + s;
                case -2:
                case 2: return "sick " + s;
                case -1:
                case 1: return "undernourished " + s;
                default: return s;
            }
        }

        private string Young(int m, string s)
        {
            switch (-m)
            {
                case -5:
                case 5: return "foetal " + s;
                case -4:
                case 4: return "baby " + s;
                case -3:
                case 3: return "preadolescent " + s;
                case -2:
                case 2: return "teenage " + s;
                case -1:
                case 1: return "underage " + s;
                default: return s;
            }
        }

        private string Big(int m, string s)
        {
            switch (m)
            {
                case 1:
                case -1: return "greater " + s;
                case 2:
                case -2: return "massive " + s;
                case 3:
                case -3: return "enormous " + s;
                case 4:
                case -4: return "giant " + s;
                case 5:
                case -5: return "titanic " + s;
                default: return s;
            }
        }

        private string Special(int m, string s)
        {
            switch (-m)
            {
                case 1:
                case -1:
                    return s.Contains(" ") ? "veteran " + s : "Battle-" + s;
                case 2:
                case -2: return "cursed " + s;
                case 3:
                case -3:
                    return s.Contains(" ") ? "warrior " + s : "Were-" + s;
                case 4:
                case -4: return "undead " + s;
                case 5:
                case -5: return "demon " + s;
                default: return s;
            }
        }

        #endregion
    }
}
