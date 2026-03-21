using System;
using System.IO;
using System.Text;
using progressquest.Models;

namespace progressquest.IO
{
    /// <summary>
    /// 存档管理器 - 处理加载、保存、备份等功能
    /// 参考 BackupManager.swift
    /// </summary>
    public class SaveManager
    {
        private readonly bool makeBackups;
        private readonly bool logEvents;
        private readonly bool exportSheets;

        public SaveManager(bool makeBackups = true, bool logEvents = false, bool exportSheets = false)
        {
            this.makeBackups = makeBackups;
            this.logEvents = logEvents;
            this.exportSheets = exportSheets;
        }

        /// <summary>
        /// 加载游戏存档
        /// </summary>
        public GameState Load(string path)
        {
            try
            {
                var saveData = DelphiSaveParser.Load(path);
                var gameState = ConvertToGameState(saveData);
                
                if (logEvents)
                    Log($"Loaded game: {path}");
                
                return gameState;
            }
            catch (Exception ex)
            {
                throw new IOException($"Failed to load game: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 保存游戏存档
        /// </summary>
        public bool Save(GameState gameState, string path)
        {
            try
            {
                // 创建备份
                if (makeBackups && File.Exists(path))
                {
                    var backupPath = Path.ChangeExtension(path, ".bak");
                    if (File.Exists(backupPath))
                        File.Delete(backupPath);
                    File.Move(path, backupPath);
                }

                // 转换为 SaveData 并保存
                var saveData = ConvertToSaveData(gameState);
                DelphiSaveWriter.Save(saveData, path);

                if (logEvents)
                    Log($"Saving game: {path}");

                // 导出角色清单
                if (exportSheets)
                    ExportCharSheet(gameState, path);

                return true;
            }
            catch (Exception ex)
            {
                throw new IOException($"Failed to save game: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取存档文件名
        /// </summary>
        public static string GetSaveFileName(GameState gameState)
        {
            var fileName = gameState.Name;
            if (!string.IsNullOrEmpty(gameState.HostName))
                fileName += $" [{gameState.HostName}]";
            fileName += ".pq";
            
            return Path.GetFullPath(fileName);
        }

        /// <summary>
        /// 导出角色清单到文本文件
        /// </summary>
        public void ExportCharSheet(GameState gameState, string savePath)
        {
            try
            {
                var sheetPath = Path.ChangeExtension(savePath, ".sheet");
                var content = GenerateCharSheet(gameState);
                File.WriteAllText(sheetPath, content, Encoding.UTF8);
            }
            catch
            {
                // 忽略导出错误
            }
        }

        /// <summary>
        /// 生成角色清单文本
        /// </summary>
        public static string GenerateCharSheet(GameState gs)
        {
            var sb = new StringBuilder();
            
            sb.AppendLine(gs.Name);
            if (!string.IsNullOrEmpty(gs.HostName))
                sb.Append($" [{gs.HostName}]");
            sb.AppendLine();
            
            sb.AppendLine($"{gs.Race} {gs.Class}");
            sb.AppendLine($"Level {gs.Level} (exp. {gs.ExpPos}/{gs.ExpMax})");
            sb.AppendLine();
            
            if (gs.Plots.Count > 0)
                sb.AppendLine($"Plot stage: {gs.Plots[^1].Name} ({gs.PlotPos}/{gs.PlotMax})");
            if (gs.Quests.Count > 0)
                sb.AppendLine($"Quest: {gs.Quests[^1].Name} ({gs.QuestPos}/{gs.QuestMax})");
            sb.AppendLine();
            
            sb.AppendLine("Stats:");
            sb.AppendLine($"  STR{gs.GetStat("STR"),7}");
            sb.AppendLine($"  CON{gs.GetStat("CON"),7}");
            sb.AppendLine($"  DEX{gs.GetStat("DEX"),7}");
            sb.AppendLine($"  INT{gs.GetStat("INT"),7}");
            sb.AppendLine($"  WIS{gs.GetStat("WIS"),7}      HP Max{gs.GetStat("HP Max"),7}");
            sb.AppendLine($"  CHA{gs.GetStat("CHA"),7}      MP Max{gs.GetStat("MP Max"),7}");
            sb.AppendLine();
            
            sb.AppendLine("Equipment:");
            foreach (var equip in gs.Equips)
            {
                if (!string.IsNullOrEmpty(equip.Item))
                    sb.AppendLine($"  {equip.Slot,-12} {equip.Item}");
            }
            sb.AppendLine();
            
            sb.AppendLine("Spell Book:");
            foreach (var spell in gs.Spells)
            {
                sb.AppendLine($"  {spell.Name} {spell.Level}");
            }
            sb.AppendLine();
            
            sb.AppendLine($"Inventory ({GetEncumbranceHint(gs)}):");
            var goldEntry = gs.Inventory.Find(i => i.Name == "Gold");
            var goldQty = goldEntry?.Quantity ?? 0;
            sb.AppendLine($"  {IndefiniteArticle("gold piece", goldQty)}");
            
            foreach (var inv in gs.Inventory)
            {
                if (inv.Name == "Gold") continue;
                if (inv.Quantity <= 0) continue;
                
                if (inv.Name.Contains(" of "))
                    sb.AppendLine($"  the {Pluralize(inv.Name, inv.Quantity)}");
                else
                    sb.AppendLine($"  {IndefiniteArticle(inv.Name, inv.Quantity)}");
            }
            sb.AppendLine();
            
            sb.AppendLine($"-- {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("-- Progress Quest 6.4 - http://progressquest.com/");
            
            return sb.ToString();
        }

        #region Conversion Methods

        private static GameState ConvertToGameState(SaveData sd)
        {
            var gs = new GameState
            {
                Name = sd.name,
                Race = sd.race,
                Class = sd.klass,
                Level = sd.level,
                Passkey = sd.passkey,
                
                ExpPos = sd.expPos,
                ExpMax = sd.expMax,
                QuestPos = sd.questPos,
                QuestMax = sd.questMax,
                PlotPos = sd.plotPos,
                PlotMax = sd.plotMax,
                TaskPos = sd.taskPos,
                TaskMax = sd.taskMax,
                
                TaskCaption = sd.taskCaption,
                TaskDisplay = sd.taskDisplay,
                QuestMonster = sd.questMonster,
                QuestMonsterTag = sd.questMonsterTag,
                
                HostName = sd.hostName,
                HostAddr = sd.hostAddr,
                Login = sd.login,
                Password = sd.password,
                Motto = sd.motto,
                Guild = sd.guild,
                
                BestEquipIdx = sd.bestEquipIdx,
                GameStyle = sd.gameStyle
            };
            
            // Stats
            foreach (var kvp in sd.stats)
                gs.SetStat(kvp.Key, kvp.Value);
            
            // Equips
            gs.Equips = new System.Collections.Generic.List<EquipEntry>();
            foreach (var eq in sd.equips)
            {
                gs.Equips.Add(new EquipEntry
                {
                    Slot = eq.slot,
                    Item = eq.item
                });
            }
            
            // Inventory
            gs.Inventory = new System.Collections.Generic.List<InventoryEntry>();
            foreach (var inv in sd.inventory)
            {
                gs.Inventory.Add(new InventoryEntry
                {
                    Name = inv.name,
                    Quantity = inv.qty
                });
            }
            
            // Spells
            gs.Spells = new System.Collections.Generic.List<SpellEntry>();
            foreach (var sp in sd.spells)
            {
                gs.Spells.Add(new SpellEntry
                {
                    Name = sp.name,
                    Level = sp.level
                });
            }
            
            // Quests
            gs.Quests = new System.Collections.Generic.List<QuestEntry>();
            foreach (var q in sd.quests)
            {
                gs.Quests.Add(new QuestEntry
                {
                    Name = q.name,
                    Completed = q.completed
                });
            }
            
            // Plots
            gs.Plots = new System.Collections.Generic.List<PlotEntry>();
            foreach (var p in sd.plots)
            {
                gs.Plots.Add(new PlotEntry
                {
                    Name = p.name,
                    Completed = p.completed
                });
            }
            
            // Task Queue
            gs.TaskQueue = sd.taskQueue;
            
            return gs;
        }

        private static SaveData ConvertToSaveData(GameState gs)
        {
            var sd = new SaveData
            {
                name = gs.Name,
                race = gs.Race,
                klass = gs.Class,
                level = gs.Level,
                passkey = gs.Passkey,
                
                expPos = gs.ExpPos,
                expMax = gs.ExpMax,
                questPos = gs.QuestPos,
                questMax = gs.QuestMax,
                plotPos = gs.PlotPos,
                plotMax = gs.PlotMax,
                taskPos = gs.TaskPos,
                taskMax = gs.TaskMax,
                
                taskCaption = gs.TaskCaption,
                taskDisplay = gs.TaskDisplay,
                questMonster = gs.QuestMonster,
                questMonsterTag = gs.QuestMonsterTag,
                
                hostName = gs.HostName,
                hostAddr = gs.HostAddr,
                login = gs.Login,
                password = gs.Password,
                motto = gs.Motto,
                guild = gs.Guild,
                
                bestEquipIdx = gs.BestEquipIdx,
                gameStyle = gs.GameStyle,
                
                stats = new System.Collections.Generic.Dictionary<string, int>(gs.Stats)
            };
            
            // Equips
            sd.equips = new System.Collections.Generic.List<EquipData>();
            foreach (var eq in gs.Equips)
            {
                sd.equips.Add(new EquipData
                {
                    slot = eq.Slot,
                    item = eq.Item
                });
            }
            
            // Inventory
            sd.inventory = new System.Collections.Generic.List<InventoryData>();
            foreach (var inv in gs.Inventory)
            {
                sd.inventory.Add(new InventoryData
                {
                    name = inv.Name,
                    qty = inv.Quantity
                });
            }
            
            // Spells
            sd.spells = new System.Collections.Generic.List<SpellData>();
            foreach (var sp in gs.Spells)
            {
                sd.spells.Add(new SpellData
                {
                    name = sp.Name,
                    level = sp.Level
                });
            }
            
            // Quests
            sd.quests = new System.Collections.Generic.List<QuestData>();
            foreach (var q in gs.Quests)
            {
                sd.quests.Add(new QuestData
                {
                    name = q.Name,
                    completed = q.Completed
                });
            }
            
            // Plots
            sd.plots = new System.Collections.Generic.List<PlotData>();
            foreach (var p in gs.Plots)
            {
                sd.plots.Add(new PlotData
                {
                    name = p.Name,
                    completed = p.Completed
                });
            }
            
            // Task Queue
            sd.taskQueue = gs.TaskQueue;
            
            return sd;
        }

        #endregion

        #region Helper Methods

        private static string Pluralize(string s, int qty)
        {
            if (qty == 1) return s;
            
            if (s.EndsWith("y"))
                return s.Substring(0, s.Length - 1) + "ies";
            if (s.EndsWith("us"))
                return s.Substring(0, s.Length - 2) + "i";
            if (s.EndsWith("ch") || s.EndsWith("x") || s.EndsWith("s"))
                return s + "es";
            if (s.EndsWith("f"))
                return s.Substring(0, s.Length - 1) + "ves";
            if (s.EndsWith("man") || s.EndsWith("Man"))
                return s.Substring(0, s.Length - 2) + "en";
            
            return s + "s";
        }

        private static string IndefiniteArticle(string s, int qty)
        {
            if (qty == 1)
            {
                var firstChar = s[0];
                if ("AEIOUaeiou\u00C0\u00E0".IndexOf(firstChar) >= 0)
                    return $"an {s}";
                else
                    return $"a {s}";
            }
            else
            {
                return $"{qty} {Pluralize(s, qty)}";
            }
        }

        private static string GetEncumbranceHint(GameState gs)
        {
            var str = gs.GetStat("STR");
            var maxEncum = 10 + str;
            var current = 0;
            foreach (var inv in gs.Inventory)
            {
                if (inv.Name != "Gold")
                    current += inv.Quantity;
            }
            return $"{current}/{maxEncum} cubits";
        }

        private void Log(string line)
        {
            // TODO: 实现日志记录到文件
            System.Diagnostics.Debug.WriteLine(line);
        }

        #endregion
    }
}
