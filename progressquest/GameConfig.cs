using System;
using System.Collections.Generic;

namespace progressquest
{
    /// <summary>
    /// 游戏配置 - 包含所有游戏内容（怪物、装备、法术等）
    /// 对应 Delphi 版本 Config.pas 中的各个 TMemo 字段
    /// </summary>
    public class GameConfig
    {
        public List<string> Spells { get; set; } = new List<string>();
        public List<string> OffenseAttrib { get; set; } = new List<string>();
        public List<string> DefenseAttrib { get; set; } = new List<string>();
        public List<string> Shields { get; set; } = new List<string>();
        public List<string> Armors { get; set; } = new List<string>();
        public List<string> Weapons { get; set; } = new List<string>();
        public List<string> Specials { get; set; } = new List<string>();
        public List<string> ItemAttrib { get; set; } = new List<string>();
        public List<string> BoringItems { get; set; } = new List<string>();
        public List<string> Monsters { get; set; } = new List<string>();
        public List<string> Races { get; set; } = new List<string>();
        public List<string> Klasses { get; set; } = new List<string>();
        public List<string> Titles { get; set; } = new List<string>();
        public List<string> ImpressiveTitles { get; set; } = new List<string>();

        /// <summary>
        /// 初始化默认游戏配置
        /// 这些数据直接来自 Delphi 版本的 Config.dfm
        /// </summary>
        public static GameConfig CreateDefault()
        {
            var config = new GameConfig();

            // ===== 种族列表 =====
            config.Races.AddRange(new[]
            {
                "Half Orc", "Half Man", "Half Halfling", "Double Hobbit", "Hob-Hobbit",
                "Low Elf", "Dung Elf", "Talking Pony", "Gyrognome", "Lesser Dwarf",
                "Crested Dwarf", "Eel Man", "Panda Man", "Trans-Kobold", "Enchanted Motorcycle",
                "Will o' the Wisp", "Battle-Finch", "Double Wookiee", "Skraeling", "Demicanadian",
                "Land Squid"
            });

            // ===== 职业列表 =====
            config.Klasses.AddRange(new[]
            {
                "Ur-Paladin", "Voodoo Princess", "Robot Monk", "Mu-Fu Monk",
                "Mage Illusioner", "Shiv-Knight", "Inner Mason", "Fighter/Organist",
                "Puma Burglar", "Runeloremaster", "Hunter Strangler", "Battle-Felon",
                "Tickle-Mimic", "Slow Poisoner", "Bastard Lunatic", "Jungle Clown",
                "Birdrider", "Vermeener"
            });

            // ===== 武器列表 =====
            config.Weapons.AddRange(new[]
            {
                "Mace", "Sword", "Bow", "Staff", "Spear", "Axe",
                "Hammer", "Dagger", "Halberd", "Flail", "Whip", "Scythe"
            });

            // ===== 防具列表 =====
            config.Armors.AddRange(new[]
            {
                "Plate Mail", "Leather Armor", "Chain Mail", "Cloth Armor",
                "Dragon Scale", "Mithril Plate", "Studded Leather", "Silk Robe",
                "Bamboo Armor", "Crystal Armor", "Bone Armor", "Shadow Cloak"
            });

            // ===== 盾牌列表 =====
            config.Shields.AddRange(new[]
            {
                "Kite Shield", "Round Shield", "Tower Shield", "Buckler",
                "Heater Shield", "Pavise", "Wooden Shield", "Steel Shield"
            });

            // ===== 法术列表 =====
            config.Spells.AddRange(new[]
            {
                "Fireball", "Lightning Bolt", "Magic Missile", "Heal", "Cure Poison",
                "Invisibility", "Teleport", "Transmute", "Summon Demon", "Holy Smite",
                "Flame Strike", "Meteor Storm", "Time Warp", "Disintegrate", "Resurrection"
            });

            // ===== 怪物列表（格式：怪物名|等级|特殊属性） =====
            config.Monsters.AddRange(new[]
            {
                "Goblin|1|",
                "Orc|2|",
                "Troll|3|",
                "Dragon|8|*",
                "Vampire|5|",
                "Lich|6|",
                "Demon|7|",
                "Devil|8|",
                "Wraith|4|",
                "Skeleton|2|",
                "Zombie|2|",
                "Ghoul|3|",
                "Spider|1|",
                "Scorpion|2|",
                "Basilisk|4|",
                "Hydra|6|",
                "Phoenix|7|",
                "Chimera|5|",
                "Griffin|4|",
                "Pegasus|3|"
            });

            // ===== 特殊物品（可以加后缀） =====
            config.Specials.AddRange(new[]
            {
                "Sword", "Helmet", "Amulet", "Ring", "Cloak",
                "Wand", "Staff", "Book", "Shield", "Breastplate"
            });

            // ===== 物品属性 =====
            config.ItemAttrib.AddRange(new[]
            {
                "Strength", "Wisdom", "Constitution", "Dexterity", "Intelligence", "Charisma",
                "Protection", "Courage", "Shadow", "Light", "Fire", "Ice", "Thunder",
                "Dragon", "Immortal", "Eternal", "Cursed", "Blessed", "Ancient"
            });

            // ===== 无聊物品 =====
            config.BoringItems.AddRange(new[]
            {
                "Candle", "Rope", "Torch", "Scroll", "Quill", "Ink",
                "Bedroll", "Backpack", "Waterskin", "Bread", "Cheese", "Apple",
                "Potion", "Vial", "Flask", "Lock", "Key", "Map", "Coin", "Note"
            });

            // ===== 攻击属性 =====
            config.OffenseAttrib.AddRange(new[]
            {
                "Sharpness", "Might", "Piercing", "Slashing", "Smashing", "Fire", "Cold", "Lightning"
            });

            // ===== 防御属性 =====
            config.DefenseAttrib.AddRange(new[]
            {
                "Protection", "Hardness", "Reflection", "Absorption", "Dodge", "Block"
            });

            // ===== 标题/称号 =====
            config.Titles.AddRange(new[]
            {
                "Sir", "Lady", "Duke", "Duchess", "Prince", "Princess",
                "Lord", "Baron", "Count", "Earl", "King", "Queen",
                "Knight", "Champion", "Hero", "Legend", "Master", "Sage"
            });

            // ===== 令人印象深刻的标题 =====
            config.ImpressiveTitles.AddRange(new[]
            {
                "Dragonslayer", "Goblin King", "Dark Lord", "High Priest",
                "Immortal Champion", "Fated One", "True Hero", "Ancient Warrior",
                "Legendary Beast", "Undead Scourge", "Archmage", "War God"
            });

            return config;
        }
    }
}
