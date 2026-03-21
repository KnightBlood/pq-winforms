using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using progressquest.Models;

namespace progressquest.IO
{
    /// <summary>
    /// Delphi .pq 存档文件解析器
    /// 参考 pq-swift-pq6/Sources/ProgressQuest/DelphiSaveParser.swift
    /// </summary>
    public static class DelphiSaveParser
    {
        #region Public API

        public static SaveData Load(string path)
        {
            var compressed = File.ReadAllBytes(path);
            var raw = ZlibDecompress(compressed);
            var components = ParseComponents(raw);
            return ExtractSaveData(components);
        }

        #endregion

        #region Zlib Decompression

        private static byte[] ZlibDecompress(byte[] data)
        {
            // 剥离 2 字节 zlib header (78 xx)，解压 raw deflate
            if (data.Length <= 2 || data[0] != 0x78)
                throw new InvalidDataException("Not a zlib stream");

            using var inputStream = new MemoryStream(data, 2, data.Length - 2);
            using var decompressStream = new DeflateStream(inputStream, CompressionMode.Decompress);
            using var outputStream = new MemoryStream();
            decompressStream.CopyTo(outputStream);
            return outputStream.ToArray();
        }

        #endregion

        #region Binary DFM Parser

        private class DFMComponent
        {
            public string ClassName { get; set; } = "";
            public string Name { get; set; } = "";
            public Dictionary<string, DFMValue> Properties { get; set; } = new();
        }

        private enum DFMValueType
        {
            Int,
            String,
            Bool,
            Binary,
            List,
            Ident,
            Set,
            Skip
        }

        private class DFMValue
        {
            public DFMValueType Type { get; set; }
            public object? Value { get; set; }
        }

        private struct Reader
        {
            private readonly byte[] data;
            public int Pos { get; set; }

            public Reader(byte[] data)
            {
                this.data = data;
                Pos = 0;
            }

            public int Remaining => data.Length - Pos;

            public byte PeekByte()
            {
                if (Pos >= data.Length) throw new EndOfStreamException();
                return data[Pos];
            }

            public byte ReadByte()
            {
                if (Pos >= data.Length) throw new EndOfStreamException();
                return data[Pos++];
            }

            public byte[] ReadBytes(int count)
            {
                if (Pos + count > data.Length) throw new EndOfStreamException();
                var result = new byte[count];
                Array.Copy(data, Pos, result, 0, count);
                Pos += count;
                return result;
            }

            public ushort ReadUInt16LE()
            {
                var bytes = ReadBytes(2);
                return (ushort)(bytes[0] | (bytes[1] << 8));
            }

            public int ReadInt32LE()
            {
                var bytes = ReadBytes(4);
                return bytes[0] | (bytes[1] << 8) | (bytes[2] << 16) | (bytes[3] << 24);
            }

            public uint ReadUInt32LE()
            {
                var bytes = ReadBytes(4);
                return (uint)(bytes[0] | (bytes[1] << 8) | (bytes[2] << 16) | (bytes[3] << 24));
            }

            public string ReadShortString()
            {
                var len = ReadByte();
                if (len == 0) return "";
                var bytes = ReadBytes(len);
                return Encoding.ASCII.GetString(bytes);
            }

            public string ReadLongString()
            {
                var len = (int)ReadUInt32LE();
                if (len == 0) return "";
                var bytes = ReadBytes(len);
                return Encoding.UTF8.GetString(bytes);
            }

            public bool PeekIsTPF0()
            {
                if (Pos + 4 > data.Length) return false;
                return data[Pos] == 0x54 && data[Pos + 1] == 0x50 &&
                       data[Pos + 2] == 0x46 && data[Pos + 3] == 0x30;
            }
        }

        private static readonly byte[] TPF0 = { 0x54, 0x50, 0x46, 0x30 }; // "TPF0"

        private static List<DFMComponent> ParseComponents(byte[] data)
        {
            var reader = new Reader(data);
            var components = new List<DFMComponent>();

            while (reader.Remaining >= 4 && reader.PeekIsTPF0())
            {
                // 消费 "TPF0" 签名
                _ = reader.ReadBytes(4);

                var comp = ParseOneComponent(ref reader);
                components.Add(comp);
            }

            if (components.Count == 0)
                throw new InvalidDataException("No components found");

            return components;
        }

        private static DFMComponent ParseOneComponent(ref Reader reader)
        {
            var className = reader.ReadShortString();
            var name = reader.ReadShortString();
            var props = new Dictionary<string, DFMValue>();

            // 读取属性直到 0x00
            while (true)
            {
                var peek = reader.ReadByte();
                if (peek == 0x00) break;
                
                // peek 是属性名的第一个字节（长度）
                reader.Pos -= 1;
                var propName = reader.ReadShortString();
                var value = ReadValue(ref reader);
                props[propName] = value;
            }

            // 子组件结束标记 (0x00)
            if (reader.Remaining > 0 && !reader.PeekIsTPF0())
            {
                var b = reader.ReadByte();
                if (b != 0x00)
                    reader.Pos -= 1;
            }

            return new DFMComponent
            {
                ClassName = className,
                Name = name,
                Properties = props
            };
        }

        private static DFMValue ReadValue(ref Reader reader)
        {
            var tag = reader.ReadByte();
            switch (tag)
            {
                case 0x01: // vaList
                    var items = new List<DFMValue>();
                    while (true)
                    {
                        var peek = reader.ReadByte();
                        if (peek == 0x00) break;
                        reader.Pos -= 1;
                        items.Add(ReadValue(ref reader));
                    }
                    return new DFMValue { Type = DFMValueType.List, Value = items };

                case 0x02: // vaInt8
                    return new DFMValue { Type = DFMValueType.Int, Value = reader.ReadByte() };

                case 0x03: // vaInt16
                    return new DFMValue { Type = DFMValueType.Int, Value = (short)reader.ReadUInt16LE() };

                case 0x04: // vaInt32
                    return new DFMValue { Type = DFMValueType.Int, Value = reader.ReadInt32LE() };

                case 0x05: // vaExtended (10 bytes)
                    _ = reader.ReadBytes(10);
                    return new DFMValue { Type = DFMValueType.Skip };

                case 0x06: // vaString
                    return new DFMValue { Type = DFMValueType.String, Value = reader.ReadShortString() };

                case 0x07: // vaIdent
                    return new DFMValue { Type = DFMValueType.Ident, Value = reader.ReadShortString() };

                case 0x08: // vaFalse
                    return new DFMValue { Type = DFMValueType.Bool, Value = false };

                case 0x09: // vaTrue
                    return new DFMValue { Type = DFMValueType.Bool, Value = true };

                case 0x0A: // vaBinary
                    var len = (int)reader.ReadUInt32LE();
                    return new DFMValue { Type = DFMValueType.Binary, Value = reader.ReadBytes(len) };

                case 0x0B: // vaSet
                    var setItems = new List<string>();
                    while (true)
                    {
                        var s = reader.ReadShortString();
                        if (string.IsNullOrEmpty(s)) break;
                        setItems.Add(s);
                    }
                    return new DFMValue { Type = DFMValueType.Set, Value = setItems };

                case 0x0C: // vaLString
                    return new DFMValue { Type = DFMValueType.String, Value = reader.ReadLongString() };

                case 0x0D: // vaNil
                    return new DFMValue { Type = DFMValueType.Skip };

                case 0x0E: // vaCollection
                    while (true)
                    {
                        var marker = reader.ReadByte();
                        if (marker == 0x00) break;
                        
                        while (true)
                        {
                            var propPeek = reader.ReadByte();
                            if (propPeek == 0x00) break;
                            reader.Pos -= 1;
                            _ = reader.ReadShortString();
                            _ = ReadValue(ref reader);
                        }
                    }
                    return new DFMValue { Type = DFMValueType.Skip };

                case 0x10: // vaSingle (4 bytes)
                    _ = reader.ReadBytes(4);
                    return new DFMValue { Type = DFMValueType.Skip };

                case 0x11: // vaCurrency (8 bytes)
                    _ = reader.ReadBytes(8);
                    return new DFMValue { Type = DFMValueType.Skip };

                case 0x12: // vaDate (8 bytes)
                    _ = reader.ReadBytes(8);
                    return new DFMValue { Type = DFMValueType.Skip };

                case 0x13: // vaWString
                    var charCount = (int)reader.ReadUInt32LE();
                    _ = reader.ReadBytes(charCount * 2);
                    return new DFMValue { Type = DFMValueType.Skip };

                case 0x14: // vaInt64
                    var lo = reader.ReadUInt32LE();
                    var hi = reader.ReadUInt32LE();
                    return new DFMValue { Type = DFMValueType.Int, Value = (long)((ulong)hi << 32 | lo) };

                case 0x15: // vaUTF8String
                    return new DFMValue { Type = DFMValueType.String, Value = reader.ReadLongString() };

                default:
                    throw new InvalidDataException($"Unknown DFM value tag: 0x{tag:X2} at offset {reader.Pos - 1}");
            }
        }

        #endregion

        #region TListView Items.Data Parser

        private struct ListViewRow
        {
            public string Caption { get; set; }
            public List<string> SubItems { get; set; }
            public int StateIndex { get; set; }
        }

        private static List<ListViewRow> ParseListViewData(byte[] data)
        {
            if (data.Length < 8) return new List<ListViewRow>();

            var reader = new Reader(data);
            _ = reader.ReadUInt32LE(); // total size
            var count = (int)reader.ReadUInt32LE();

            var rows = new List<ListViewRow>();
            for (var i = 0; i < count; i++)
            {
                _ = reader.ReadInt32LE();  // ImageIndex
                var stateIdx = reader.ReadInt32LE(); // StateIndex
                _ = reader.ReadInt32LE();  // GroupID
                var subItemCount = reader.ReadInt32LE();
                _ = reader.ReadInt32LE();  // flags

                var captionLen = reader.ReadByte();
                var captionData = captionLen > 0 ? reader.ReadBytes(captionLen) : Array.Empty<byte>();
                var caption = Encoding.UTF8.GetString(captionData);

                var subItems = new List<string>();
                for (var j = 0; j < subItemCount; j++)
                {
                    var subLen = reader.ReadByte();
                    var subData = subLen > 0 ? reader.ReadBytes(subLen) : Array.Empty<byte>();
                    subItems.Add(Encoding.UTF8.GetString(subData));
                }

                rows.Add(new ListViewRow
                {
                    Caption = caption,
                    SubItems = subItems,
                    StateIndex = stateIdx
                });
            }
            return rows;
        }

        #endregion

        #region Extract SaveData from Components

        private static SaveData ExtractSaveData(List<DFMComponent> components)
        {
            var byName = new Dictionary<string, DFMComponent>();
            foreach (var c in components)
                byName[c.Name] = c;

            var sd = new SaveData();

            // --- Traits (character name, race, class, level) ---
            if (byName.TryGetValue("Traits", out var traits))
            {
                if (TryGetListViewRows(traits, "Items.Data", out var rows) && rows.Count >= 4)
                {
                    sd.name = rows[0].SubItems.Count > 0 ? rows[0].SubItems[0] : "";
                    sd.race = rows[1].SubItems.Count > 0 ? rows[1].SubItems[0] : "";
                    sd.klass = rows[2].SubItems.Count > 0 ? rows[2].SubItems[0] : "";
                    if (!int.TryParse(rows[3].SubItems.Count > 0 ? rows[3].SubItems[0] : "1", out var level))
                        level = 1;
                    sd.level = level;
                }
                sd.passkey = GetIntProp(traits, "Tag");
            }

            // --- Stats ---
            if (byName.TryGetValue("Stats", out var stats))
            {
                if (TryGetListViewRows(stats, "Items.Data", out var statRows))
                {
                    var names = new[] { "STR", "CON", "DEX", "INT", "WIS", "CHA", "HP Max", "MP Max" };
                    for (var i = 0; i < names.Length && i < statRows.Count; i++)
                    {
                        var valueStr = statRows[i].SubItems.Count > 0 ? statRows[i].SubItems[0] : "0";
                        if (int.TryParse(valueStr, out var value))
                            sd.stats[names[i]] = value;
                        else
                            sd.stats[names[i]] = 0;
                    }
                }
                sd.motto = GetStringProp(stats, "Hint");
            }

            // --- Experience ---
            if (byName.TryGetValue("ExpBar", out var exp))
            {
                sd.expPos = GetIntProp(exp, "Position");
                sd.expMax = GetIntProp(exp, "Max", 100);
            }

            // --- Spells ---
            if (byName.TryGetValue("Spells", out var spells))
            {
                if (TryGetListViewRows(spells, "Items.Data", out var spellRows))
                {
                    sd.spells = new List<SpellData>();
                    foreach (var row in spellRows)
                    {
                        sd.spells.Add(new SpellData
                        {
                            name = row.Caption,
                            level = row.SubItems.Count > 0 ? row.SubItems[0] : "I"
                        });
                    }
                }
                sd.hostName = GetStringProp(spells, "Hint");
            }

            // --- Equipment ---
            if (byName.TryGetValue("Equips", out var equips))
            {
                if (TryGetListViewRows(equips, "Items.Data", out var equipRows))
                {
                    sd.equips = new List<EquipData>();
                    foreach (var row in equipRows)
                    {
                        sd.equips.Add(new EquipData
                        {
                            slot = row.Caption,
                            item = row.SubItems.Count > 0 ? row.SubItems[0] : ""
                        });
                    }
                }
                sd.bestEquipIdx = GetIntProp(equips, "Tag");
                sd.hostAddr = GetStringProp(equips, "Hint");
            }

            // --- Inventory ---
            if (byName.TryGetValue("Inventory", out var inv))
            {
                if (TryGetListViewRows(inv, "Items.Data", out var invRows))
                {
                    sd.inventory = new List<InventoryData>();
                    foreach (var row in invRows)
                    {
                        var qtyStr = row.SubItems.Count > 0 ? row.SubItems[0] : "0";
                        if (!int.TryParse(qtyStr, out var qty))
                            qty = 0;
                        sd.inventory.Add(new InventoryData
                        {
                            name = row.Caption,
                            qty = qty
                        });
                    }
                }
                sd.login = GetStringProp(inv, "Hint");
            }

            // --- Quests ---
            if (byName.TryGetValue("Quests", out var quests))
            {
                if (TryGetListViewRows(quests, "Items.Data", out var questRows))
                {
                    sd.quests = new List<QuestData>();
                    foreach (var row in questRows)
                    {
                        sd.quests.Add(new QuestData
                        {
                            name = row.Caption,
                            completed = row.StateIndex == 1
                        });
                    }
                }
            }
            if (byName.TryGetValue("QuestBar", out var questBar))
            {
                sd.questPos = GetIntProp(questBar, "Position");
                sd.questMax = GetIntProp(questBar, "Max", 100);
            }

            // --- Plots ---
            if (byName.TryGetValue("Plots", out var plots))
            {
                if (TryGetListViewRows(plots, "Items.Data", out var plotRows))
                {
                    sd.plots = new List<PlotData>();
                    foreach (var row in plotRows)
                    {
                        sd.plots.Add(new PlotData
                        {
                            name = row.Caption,
                            completed = row.StateIndex == 1
                        });
                    }
                }
                sd.password = GetStringProp(plots, "Hint");
            }
            if (byName.TryGetValue("PlotBar", out var plotBar))
            {
                sd.plotPos = GetIntProp(plotBar, "Position");
                sd.plotMax = GetIntProp(plotBar, "Max", 26);
            }

            // --- Task state ---
            if (byName.TryGetValue("fTask", out var fTask))
                sd.taskCaption = GetStringProp(fTask, "Caption");
            
            if (byName.TryGetValue("TaskBar", out var taskBar))
            {
                sd.taskPos = GetIntProp(taskBar, "Position");
                sd.taskMax = GetIntProp(taskBar, "Max", 1);
            }

            if (byName.TryGetValue("Kill", out var kill))
                sd.taskDisplay = GetStringProp(kill, "SimpleText");

            // --- Quest monster ---
            if (byName.TryGetValue("fQuest", out var fQuest))
            {
                sd.questMonster = GetStringProp(fQuest, "Caption");
                sd.questMonsterTag = GetIntProp(fQuest, "Tag");
            }

            // --- Task queue ---
            if (byName.TryGetValue("fQueue", out var fQueue))
            {
                if (fQueue.Properties.TryGetValue("Items.Strings", out var listVal) && 
                    listVal.Type == DFMValueType.List)
                {
                    var list = (List<DFMValue>)listVal.Value!;
                    sd.taskQueue = new List<string>();
                    foreach (var item in list)
                    {
                        if (item.Type == DFMValueType.String)
                            sd.taskQueue.Add((string)item.Value!);
                    }
                }
            }

            // --- Game style ---
            if (byName.TryGetValue("InventoryLabelAlsoGameStyle", out var invLabel))
                sd.gameStyle = GetIntProp(invLabel, "Tag", 3);

            // --- Guild ---
            if (byName.TryGetValue("Label1", out var label1))
                sd.guild = GetStringProp(label1, "Hint");

            return sd;
        }

        #endregion

        #region Helpers

        private static int GetIntProp(DFMComponent comp, string name, int defaultValue = 0)
        {
            if (!comp.Properties.TryGetValue(name, out var val)) return defaultValue;
            if (val.Type == DFMValueType.Int)
            {
                // 处理不同整数类型
                if (val.Value is byte b)
                    return b;
                if (val.Value is short s)
                    return s;
                if (val.Value is int i)
                    return i;
                if (val.Value is long l)
                    return (int)l;
                return defaultValue;
            }
            return defaultValue;
        }

        private static string GetStringProp(DFMComponent comp, string name)
        {
            if (!comp.Properties.TryGetValue(name, out var val)) return "";
            if (val.Type == DFMValueType.String) return (string)val.Value!;
            if (val.Type == DFMValueType.Ident) return (string)val.Value!;
            return "";
        }

        private static bool TryGetListViewRows(DFMComponent comp, string propName, out List<ListViewRow> rows)
        {
            rows = new List<ListViewRow>();
            if (!comp.Properties.TryGetValue(propName, out var val)) return false;
            if (val.Type != DFMValueType.Binary) return false;
            
            try
            {
                rows = ParseListViewData((byte[])val.Value!);
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }
}
