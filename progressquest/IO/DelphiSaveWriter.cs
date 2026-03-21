using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using progressquest.Models;

namespace progressquest.IO
{
    /// <summary>
    /// Delphi .pq 存档文件写入器
    /// 参考 pq-swift-pq6/Sources/ProgressQuest/DelphiSaveWriter.swift
    /// </summary>
    public static class DelphiSaveWriter
    {
        #region Public API

        public static void Save(SaveData sd, string path)
        {
            var stream = BuildComponentStream(sd);
            var compressed = ZlibCompress(StreamToBytes(stream));
            File.WriteAllBytes(path, compressed);
        }

        #endregion

        #region Value Types

        private enum ValueType
        {
            Int,
            String,
            Binary,
            StringList
        }

        private class Value
        {
            public ValueType Type { get; set; }
            public object? Data { get; set; }
        }

        #endregion

        #region Zlib Compression

        private static byte[] ZlibCompress(byte[] data)
        {
            using var inputStream = new MemoryStream(data);
            using var outputStream = new MemoryStream();
            
            // zlib header: 0x78 0x9C (deflate, 32KB window)
            outputStream.WriteByte(0x78);
            outputStream.WriteByte(0x9C);
            
            // Deflate 压缩
            using (var compressStream = new DeflateStream(outputStream, CompressionMode.Compress, true))
            {
                inputStream.CopyTo(compressStream);
            }
            
            // Adler32 校验和
            var adler = Adler32(data);
            outputStream.WriteByte((byte)((adler >> 24) & 0xFF));
            outputStream.WriteByte((byte)((adler >> 16) & 0xFF));
            outputStream.WriteByte((byte)((adler >> 8) & 0xFF));
            outputStream.WriteByte((byte)(adler & 0xFF));
            
            return outputStream.ToArray();
        }

        private static uint Adler32(byte[] data)
        {
            const uint MOD_ADLER = 65521;
            uint a = 1, b = 0;
            
            foreach (var byteVal in data)
            {
                a = (a + byteVal) % MOD_ADLER;
                b = (b + a) % MOD_ADLER;
            }
            
            return (b << 16) | a;
        }

        #endregion

        #region Stream Builder

        private static MemoryStream BuildComponentStream(SaveData sd)
        {
            var outStream = new MemoryStream();

            // Traits
            var traitRows = new List<(string caption, List<string> subItems)>
            {
                ("Name", new List<string> { sd.name }),
                ("Race", new List<string> { sd.race }),
                ("Class", new List<string> { sd.klass }),
                ("Level", new List<string> { sd.level.ToString() })
            };
            outStream.Write(Component("TListView", "Traits", LVProps(traitRows, sd.passkey)));

            // Stats
            var statNames = new[] { "STR", "CON", "DEX", "INT", "WIS", "CHA", "HP Max", "MP Max" };
            var statRows = new List<(string, List<string>)>();
            foreach (var name in statNames)
            {
                var val = sd.stats.TryGetValue(name, out var v) ? v.ToString() : "0";
                statRows.Add((name, new List<string> { val }));
            }
            var sp = LVProps(statRows);
            if (!string.IsNullOrEmpty(sd.motto))
                sp.Add(("Hint", new Value { Type = ValueType.String, Data = sd.motto }));
            outStream.Write(Component("TListView", "Stats", sp));

            // ExpBar
            outStream.Write(Component("TGauge", "ExpBar", new List<(string, Value)>
            {
                ("Position", new Value { Type = ValueType.Int, Data = sd.expPos }),
                ("Max", new Value { Type = ValueType.Int, Data = sd.expMax })
            }));

            // Spells
            var spellRows = new List<(string, List<string>)>();
            foreach (var spell in sd.spells)
                spellRows.Add((spell.name, new List<string> { spell.level }));
            var slp = LVProps(spellRows);
            if (!string.IsNullOrEmpty(sd.hostName))
                slp.Add(("Hint", new Value { Type = ValueType.String, Data = sd.hostName }));
            outStream.Write(Component("TListView", "Spells", slp));

            // Equips
            var equipRows = new List<(string, List<string>)>();
            foreach (var equip in sd.equips)
                equipRows.Add((equip.slot, new List<string> { equip.item }));
            var eqp = LVProps(equipRows, sd.bestEquipIdx);
            if (!string.IsNullOrEmpty(sd.hostAddr))
                eqp.Add(("Hint", new Value { Type = ValueType.String, Data = sd.hostAddr }));
            outStream.Write(Component("TListView", "Equips", eqp));

            // Inventory
            var invRows = new List<(string, List<string>)>();
            foreach (var inv in sd.inventory)
                invRows.Add((inv.name, new List<string> { inv.qty.ToString() }));
            var ivp = LVProps(invRows);
            if (!string.IsNullOrEmpty(sd.login))
                ivp.Add(("Hint", new Value { Type = ValueType.String, Data = sd.login }));
            outStream.Write(Component("TListView", "Inventory", ivp));

            // Quests
            var questRows = new List<(string, List<string>, int)>();
            foreach (var quest in sd.quests)
                questRows.Add((quest.name, new List<string>(), quest.completed ? 1 : 0));
            outStream.Write(Component("TListView", "Quests", LVProps(questRows)));

            // QuestBar
            outStream.Write(Component("TGauge", "QuestBar", new List<(string, Value)>
            {
                ("Position", new Value { Type = ValueType.Int, Data = sd.questPos }),
                ("Max", new Value { Type = ValueType.Int, Data = sd.questMax })
            }));

            // Plots
            var plotRows = new List<(string, List<string>, int)>();
            foreach (var plot in sd.plots)
                plotRows.Add((plot.name, new List<string>(), plot.completed ? 1 : 0));
            var plp = LVProps(plotRows);
            if (!string.IsNullOrEmpty(sd.password))
                plp.Add(("Hint", new Value { Type = ValueType.String, Data = sd.password }));
            outStream.Write(Component("TListView", "Plots", plp));

            // PlotBar
            outStream.Write(Component("TGauge", "PlotBar", new List<(string, Value)>
            {
                ("Position", new Value { Type = ValueType.Int, Data = sd.plotPos }),
                ("Max", new Value { Type = ValueType.Int, Data = sd.plotMax })
            }));

            // fTask
            outStream.Write(Component("TLabel", "fTask", new List<(string, Value)>
            {
                ("Caption", new Value { Type = ValueType.String, Data = sd.taskCaption })
            }));

            // TaskBar
            outStream.Write(Component("TGauge", "TaskBar", new List<(string, Value)>
            {
                ("Position", new Value { Type = ValueType.Int, Data = sd.taskPos }),
                ("Max", new Value { Type = ValueType.Int, Data = sd.taskMax })
            }));

            // Kill
            outStream.Write(Component("TGauge", "Kill", new List<(string, Value)>
            {
                ("SimpleText", new Value { Type = ValueType.String, Data = sd.taskDisplay })
            }));

            // fQuest
            var fqp = new List<(string, Value)> { ("Caption", new Value { Type = ValueType.String, Data = sd.questMonster }) };
            if (sd.questMonsterTag != 0)
                fqp.Add(("Tag", new Value { Type = ValueType.Int, Data = sd.questMonsterTag }));
            outStream.Write(Component("TLabel", "fQuest", fqp));

            // fQueue
            var fqueueP = new List<(string, Value)>();
            if (sd.taskQueue.Count > 0)
                fqueueP.Add(("Items.Strings", new Value { Type = ValueType.StringList, Data = sd.taskQueue }));
            outStream.Write(Component("TListBox", "fQueue", fqueueP));

            // InventoryLabelAlsoGameStyle
            outStream.Write(Component("TLabel", "InventoryLabelAlsoGameStyle", new List<(string, Value)>
            {
                ("Tag", new Value { Type = ValueType.Int, Data = sd.gameStyle })
            }));

            // Label1
            var l1p = new List<(string, Value)>();
            if (!string.IsNullOrEmpty(sd.guild))
                l1p.Add(("Hint", new Value { Type = ValueType.String, Data = sd.guild }));
            outStream.Write(Component("TLabel", "Label1", l1p));

            return outStream;
        }

        #endregion

        #region Component Encoding

        private static byte[] Component(string className, string name, List<(string propName, Value value)> props)
        {
            var d = new MemoryStream();
            d.Write(TPF0);
            d.Write(ShortStr(className));
            d.Write(ShortStr(name));
            
            foreach (var (pname, val) in props)
            {
                d.Write(ShortStr(pname));
                d.Write(Encode(val));
            }
            
            d.WriteByte(0x00); // end properties
            d.WriteByte(0x00); // end children
            
            return d.ToArray();
        }

        private static readonly byte[] TPF0 = { 0x54, 0x50, 0x46, 0x30 }; // "TPF0"

        private static byte[] ShortStr(string s)
        {
            var bytes = Encoding.ASCII.GetBytes(s);
            var len = Math.Min(bytes.Length, 255);
            var result = new byte[len + 1];
            result[0] = (byte)len;
            Array.Copy(bytes, 0, result, 1, len);
            return result;
        }

        private static byte[] Encode(Value v)
        {
            var d = new MemoryStream();
            
            switch (v.Type)
            {
                case ValueType.Int:
                    var n = (int)v.Data!;
                    if (n >= 0 && n <= 255)
                    {
                        d.WriteByte(0x02); // vaInt8
                        d.WriteByte((byte)n);
                    }
                    else if (n >= 256 && n <= 65535)
                    {
                        d.WriteByte(0x03); // vaInt16
                        d.WriteByte((byte)(n & 0xFF));
                        d.WriteByte((byte)((n >> 8) & 0xFF));
                    }
                    else
                    {
                        d.WriteByte(0x04); // vaInt32
                        var u = unchecked((uint)n);
                        d.WriteByte((byte)(u & 0xFF));
                        d.WriteByte((byte)((u >> 8) & 0xFF));
                        d.WriteByte((byte)((u >> 16) & 0xFF));
                        d.WriteByte((byte)((u >> 24) & 0xFF));
                    }
                    break;

                case ValueType.String:
                    var strBytes = Encoding.UTF8.GetBytes((string)v.Data!);
                    if (strBytes.Length <= 255)
                    {
                        d.WriteByte(0x06); // vaString
                        d.Write(ShortStr((string)v.Data!));
                    }
                    else
                    {
                        d.WriteByte(0x0C); // vaLString
                        AppendU32(d, (uint)strBytes.Length);
                        d.Write(strBytes);
                    }
                    break;

                case ValueType.Binary:
                    var data = (byte[])v.Data!;
                    d.WriteByte(0x0A); // vaBinary
                    AppendU32(d, (uint)data.Length);
                    d.Write(data);
                    break;

                case ValueType.StringList:
                    var strings = (List<string>)v.Data!;
                    d.WriteByte(0x01); // vaList
                    foreach (var s in strings)
                    {
                        d.WriteByte(0x06); // vaString
                        d.Write(ShortStr(s));
                    }
                    d.WriteByte(0x00); // end list
                    break;
            }
            
            return d.ToArray();
        }

        #endregion

        #region ListView Data

        private struct LVRow
        {
            public string caption;
            public List<string> subItems;
            public int stateIndex;
            
            public LVRow(string c, List<string> s, int i = 0)
            {
                caption = c;
                subItems = s;
                stateIndex = i;
            }
        }

        private static List<(string, Value)> LVProps(List<(string, List<string>)> rows, int tag = 0)
        {
            var lvRows = new List<LVRow>();
            foreach (var (c, s) in rows)
                lvRows.Add(new LVRow(c, s, 0));
            return LVProps(lvRows, tag);
        }

        private static List<(string, Value)> LVProps(List<(string, List<string>, int)> rows, int tag = 0)
        {
            var lvRows = new List<LVRow>();
            foreach (var (c, s, i) in rows)
                lvRows.Add(new LVRow(c, s, i));
            return LVProps(lvRows, tag);
        }

        private static List<(string, Value)> LVProps(List<LVRow> rows, int tag = 0)
        {
            var props = new List<(string, Value)>
            {
                ("Items.Data", new Value { Type = ValueType.Binary, Data = BuildLVData(rows) })
            };
            if (tag != 0)
                props.Add(("Tag", new Value { Type = ValueType.Int, Data = tag }));
            return props;
        }

        private static byte[] BuildLVData(List<LVRow> rows)
        {
            var items = new MemoryStream();
            AppendU32(items, (uint)rows.Count);
            
            foreach (var row in rows)
            {
                AppendI32(items, -1);                           // ImageIndex
                AppendI32(items, row.stateIndex);               // StateIndex
                AppendI32(items, -1);                           // GroupID
                AppendI32(items, row.subItems.Count);           // SubItemCount
                AppendI32(items, 0);                            // flags
                
                var cap = Encoding.UTF8.GetBytes(row.caption);
                var capLen = Math.Min(cap.Length, 255);
                items.WriteByte((byte)capLen);
                items.Write(cap, 0, capLen);
                
                foreach (var sub in row.subItems)
                {
                    var sb = Encoding.UTF8.GetBytes(sub);
                    var subLen = Math.Min(sb.Length, 255);
                    items.WriteByte((byte)subLen);
                    items.Write(sb, 0, subLen);
                }
            }
            
            var result = new MemoryStream();
            AppendU32(result, (uint)items.Length);
            result.Write(items.ToArray());
            return result.ToArray();
        }

        private static void AppendU32(MemoryStream d, uint v)
        {
            d.WriteByte((byte)(v & 0xFF));
            d.WriteByte((byte)((v >> 8) & 0xFF));
            d.WriteByte((byte)((v >> 16) & 0xFF));
            d.WriteByte((byte)((v >> 24) & 0xFF));
        }

        private static void AppendI32(MemoryStream d, int v)
        {
            AppendU32(d, unchecked((uint)v));
        }

        #endregion

        #region Helpers

        private static byte[] StreamToBytes(MemoryStream stream)
        {
            return stream.ToArray();
        }

        #endregion
    }
}
