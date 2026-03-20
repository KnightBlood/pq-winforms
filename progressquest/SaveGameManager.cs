using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Linq;

namespace progressquest
{
    /// <summary>
    /// 保存游戏管理器 - 处理游戏存档的保存与加载
    /// 支持现代 JSON 格式和与 Delphi/Lazarus 版本的兼容性
    /// </summary>
    public class SaveGameManager
    {
        private const string FileExtension = ".pq";
        private const string SaveSignature = "PQCSHARP1";
        private const int SaveVersion = 1;

        public static void SaveGame(CharacterData character, string filePath)
        {
            var saveData = new SaveGameData { Character = character, SaveTime = DateTime.Now, Version = SaveVersion };
            string json = JsonSerializer.Serialize(saveData, new JsonSerializerOptions { WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);
            byte[] compressedData = CompressData(jsonBytes);
            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            byte[] signature = Encoding.ASCII.GetBytes(SaveSignature);
            fs.Write(signature, 0, signature.Length);
            fs.Write(BitConverter.GetBytes(SaveVersion), 0, 4);
            fs.Write(compressedData, 0, compressedData.Length);
        }

        public static CharacterData LoadGame(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException($"Save file not found: {filePath}");
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            byte[] signatureBytes = new byte[SaveSignature.Length];
            int read = fs.Read(signatureBytes, 0, signatureBytes.Length);
            if (read != signatureBytes.Length) throw new EndOfStreamException("Failed to read save signature");
            string signature = Encoding.ASCII.GetString(signatureBytes);
            if (signature != SaveSignature)
            {
                return LoadLegacyDelphi(filePath);
            }
            byte[] versionBytes = new byte[4]; 
            read = fs.Read(versionBytes, 0, 4); 
            if (read != 4) throw new EndOfStreamException("Failed to read save version");
            int version = BitConverter.ToInt32(versionBytes, 0);
            if (version != SaveVersion) throw new InvalidOperationException($"Unsupported save version: {version}");
            byte[] compressedData = new byte[fs.Length - fs.Position]; 
            read = fs.Read(compressedData, 0, compressedData.Length);
            if (read != compressedData.Length) throw new EndOfStreamException("Failed to read compressed data");
            byte[] jsonBytes = DecompressData(compressedData); 
            string json = Encoding.UTF8.GetString(jsonBytes);
            var saveData = JsonSerializer.Deserialize<SaveGameData>(json);
            return saveData?.Character ?? throw new InvalidOperationException("Failed to deserialize save data");
        }

        // ---------- Legacy Delphi (.pq) support using a component-stream parser (ported from pq-swift-pq6) ----------

        private static CharacterData LoadLegacyDelphi(string filePath)
        {
            byte[] allData = File.ReadAllBytes(filePath);
            byte[] decompressed = DecompressZlib(allData);
            var components = ParseComponents(decompressed);
            var c = ExtractCharacterFromComponents(components);
            if (string.IsNullOrEmpty(c.Name)) c.Name = Path.GetFileNameWithoutExtension(filePath);
            return c;
        }

        // zlib decompression (skip 2-byte header)
        private static byte[] DecompressZlib(byte[] data)
        {
            if (data.Length < 2 || data[0] != 0x78)
                throw new InvalidOperationException("Invalid zlib header");
            
            using var input = new MemoryStream(data);
            using var output = new MemoryStream();
            
            // Skip 2-byte zlib header (0x78 0x9C)
            input.Seek(2, SeekOrigin.Begin);
            
            // Decompress raw deflate stream
            using (var deflate = new DeflateStream(input, CompressionMode.Decompress))
            {
                deflate.CopyTo(output);
            }
            
            return output.ToArray();
        }

        // ---------------- DFM component stream parser ----------------
        private class DfmValue
        {
            public enum ValueKind { Int, String, Bool, Binary, List, Ident, Set, Skip }
            public ValueKind Kind { get; set; }
            public object Value { get; set; }
            public DfmValue(ValueKind k, object v) { Kind = k; Value = v; }
        }
        private class DfmComponent { public string ClassName; public string Name; public Dictionary<string, DfmValue> Properties = new Dictionary<string, DfmValue>(StringComparer.Ordinal); public DfmComponent(string c, string n) { ClassName = c; Name = n; } }

        private struct BinReader
        {
            private readonly byte[] data;
            public int Pos;
            
            public BinReader(byte[] d)
            {
                data = d;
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
            
            public byte[] ReadBytes(int n)
            {
                if (Pos + n > data.Length) throw new EndOfStreamException();
                var arr = new byte[n];
                Array.Copy(data, Pos, arr, 0, n);
                Pos += n;
                return arr;
            }
            
            public ushort ReadUInt16LE()
            {
                var b = ReadBytes(2);
                return (ushort)(b[0] | (b[1] << 8));
            }
            
            public int ReadInt32LE()
            {
                var b = ReadBytes(4);
                uint v = (uint)(b[0] | (b[1] << 8) | (b[2] << 16) | (b[3] << 24));
                return (int)v;
            }
            
            public uint ReadUInt32LE()
            {
                var b = ReadBytes(4);
                return (uint)(b[0] | (b[1] << 8) | (b[2] << 16) | (b[3] << 24));
            }
            
            public string ReadShortString()
            {
                byte len = ReadByte();
                if (len == 0) return string.Empty;
                var bs = ReadBytes(len);
                // Try ASCII first, then UTF-8 (matching Swift implementation)
                string s = Encoding.ASCII.GetString(bs);
                if (string.IsNullOrEmpty(s))
                    s = Encoding.UTF8.GetString(bs);
                return s ?? string.Empty;
            }
            
            public string ReadLongString()
            {
                uint len = ReadUInt32LE();
                if (len == 0) return string.Empty;
                var bs = ReadBytes((int)len);
                return Encoding.UTF8.GetString(bs) ?? Encoding.ASCII.GetString(bs) ?? string.Empty;
            }
            
            public bool PeekIsTPF0()
            {
                if (Pos + 4 > data.Length) return false;
                return data[Pos] == 0x54 && data[Pos + 1] == 0x50 && 
                       data[Pos + 2] == 0x46 && data[Pos + 3] == 0x30;
            }
        }

        private static List<DfmComponent> ParseComponents(byte[] data)
        {
            var comps = new List<DfmComponent>();
            var reader = new BinReader(data);
            int maxIterations = 10000; // 防止无限循环
            int iterations = 0;
            
            while (reader.Remaining >= 4 && reader.PeekIsTPF0() && iterations < maxIterations)
            {
                reader.ReadBytes(4); // consume TPF0
                var comp = ParseOneComponent(ref reader);
                comps.Add(comp);
                iterations++;
            }
            
            if (iterations >= maxIterations)
            {
                throw new InvalidOperationException($"Too many components detected. Possible corrupted save file at position {reader.Pos}");
            }
            
            if (comps.Count == 0) throw new InvalidOperationException("No components found");
            return comps;
        }

        private static DfmComponent ParseOneComponent(ref BinReader reader)
        {
            var className = reader.ReadShortString();
            var name = reader.ReadShortString();
            var comp = new DfmComponent(className, name);
            
            int maxProps = 1000; // 防止单个组件属性过多
            int propCount = 0;
            
            while (true && propCount < maxProps)
            {
                byte b = reader.ReadByte();
                if (b == 0x00) break; // End of properties marker
                
                reader.Pos -= 1; // Put back the byte
                var propName = reader.ReadShortString();
                var val = ReadValue(ref reader);
                comp.Properties[propName] = val;
                propCount++;
            }
            
            // Skip optional trailing zero before next component
            if (reader.Remaining > 0 && !reader.PeekIsTPF0())
            {
                byte b2 = reader.ReadByte();
                if (b2 != 0x00) reader.Pos -= 1;
            }
            
            return comp;
        }

        private static DfmValue ReadValue(ref BinReader reader)
        {
            byte tag = reader.ReadByte();
            switch (tag)
            {
                case 0x01:
                    var list = new List<DfmValue>();
                    while (true) { byte p = reader.ReadByte(); if (p == 0x00) break; reader.Pos -= 1; list.Add(ReadValue(ref reader)); }
                    return new DfmValue(DfmValue.ValueKind.List, list);
                case 0x02: return new DfmValue(DfmValue.ValueKind.Int, (int)reader.ReadByte());
                case 0x03: return new DfmValue(DfmValue.ValueKind.Int, (int)(short)reader.ReadUInt16LE());
                case 0x04: return new DfmValue(DfmValue.ValueKind.Int, reader.ReadInt32LE());
                case 0x05: reader.ReadBytes(10); return new DfmValue(DfmValue.ValueKind.Skip, null!);
                case 0x06: return new DfmValue(DfmValue.ValueKind.String, reader.ReadShortString());
                case 0x07: return new DfmValue(DfmValue.ValueKind.Ident, reader.ReadShortString());
                case 0x08: return new DfmValue(DfmValue.ValueKind.Bool, false);
                case 0x09: return new DfmValue(DfmValue.ValueKind.Bool, true);
                case 0x0A: var len = (int)reader.ReadUInt32LE(); return new DfmValue(DfmValue.ValueKind.Binary, reader.ReadBytes(len));
                case 0x0B: var set = new List<string>(); while (true) { var s = reader.ReadShortString(); if (string.IsNullOrEmpty(s)) break; set.Add(s); } return new DfmValue(DfmValue.ValueKind.Set, set);
                case 0x0C: return new DfmValue(DfmValue.ValueKind.String, reader.ReadLongString());
                case 0x0D: return new DfmValue(DfmValue.ValueKind.Skip, null!);
                case 0x0E:
                    while (true) { byte marker = reader.ReadByte(); if (marker == 0x00) break; while (true) { byte propPeek = reader.ReadByte(); if (propPeek == 0x00) break; reader.Pos -= 1; var pn = reader.ReadShortString(); _ = ReadValue(ref reader); } }
                    return new DfmValue(DfmValue.ValueKind.Skip, null!);
                case 0x10: reader.ReadBytes(4); return new DfmValue(DfmValue.ValueKind.Skip, null!);
                case 0x11: reader.ReadBytes(8); return new DfmValue(DfmValue.ValueKind.Skip, null!);
                case 0x12: reader.ReadBytes(8); return new DfmValue(DfmValue.ValueKind.Skip, null!);
                case 0x13: var charCount = (int)reader.ReadUInt32LE(); reader.ReadBytes(charCount * 2); return new DfmValue(DfmValue.ValueKind.Skip, null!);
                case 0x14: var lo = reader.ReadUInt32LE(); var hi = reader.ReadUInt32LE(); long combined = ((long)hi << 32) | lo; return new DfmValue(DfmValue.ValueKind.Int, (int)combined);
                case 0x15: return new DfmValue(DfmValue.ValueKind.String, reader.ReadLongString());
                default: throw new InvalidOperationException($"Unknown DFM value tag: 0x{tag:X2} at offset {reader.Pos - 1}");
            }
        }

        private struct ListViewRow { public string Caption; public List<string> SubItems; public int StateIndex; }

        private static List<ListViewRow> ParseListViewData(byte[] data)
        {
            if (data == null || data.Length < 8) return new List<ListViewRow>();
            var reader = new BinReader(data);
            
            // Read total size (skip it, matching Swift implementation)
            _ = reader.ReadUInt32LE();
            
            // Read row count
            int count = (int)reader.ReadUInt32LE();
            var rows = new List<ListViewRow>();
            
            for (int i = 0; i < count; i++)
            {
                // ImageIndex (skip)
                _ = reader.ReadInt32LE();
                
                // StateIndex
                int stateIdx = reader.ReadInt32LE();
                
                // GroupID (skip)
                _ = reader.ReadInt32LE();
                
                // SubItemCount
                int subItemCount = reader.ReadInt32LE();
                
                // flags (skip)
                _ = reader.ReadInt32LE();
                
                // Caption (length-prefixed byte string)
                int captionLen = reader.ReadByte();
                var caption = captionLen > 0 ? Encoding.UTF8.GetString(reader.ReadBytes(captionLen)) : string.Empty;
                
                // SubItems (each is length-prefixed)
                var subs = new List<string>();
                for (int si = 0; si < subItemCount; si++)
                {
                    int subLen = reader.ReadByte();
                    var sub = subLen > 0 ? Encoding.UTF8.GetString(reader.ReadBytes(subLen)) : string.Empty;
                    subs.Add(sub);
                }
                
                rows.Add(new ListViewRow { Caption = caption, SubItems = subs, StateIndex = stateIdx });
            }
            
            return rows;
        }

        private static List<ListViewRow>? ListViewRows(DfmComponent comp, string propName)
        {
            if (!comp.Properties.TryGetValue(propName, out var val)) return null;
            if (val.Kind == DfmValue.ValueKind.Binary && val.Value is byte[] b) return ParseListViewData(b);
            return null;
        }

        private static int IntProp(DfmComponent comp, string name, int def = 0)
        {
            if (!comp.Properties.TryGetValue(name, out var v)) return def;
            if (v.Kind == DfmValue.ValueKind.Int && v.Value is int iv) return iv;
            return def;
        }

        private static string StringProp(DfmComponent comp, string name)
        {
            if (!comp.Properties.TryGetValue(name, out var v)) return string.Empty;
            if (v.Kind == DfmValue.ValueKind.String && v.Value is string s) return s;
            if (v.Kind == DfmValue.ValueKind.Ident && v.Value is string id) return id;
            return string.Empty;
        }

        private static CharacterData ExtractCharacterFromComponents(List<DfmComponent> components)
        {
            var byName = new Dictionary<string, DfmComponent>(StringComparer.Ordinal);
            foreach (var comp in components) byName[comp.Name] = comp;
            var sd = new CharacterData();

            if (byName.TryGetValue("Traits", out var traits))
            {
                var rows = ListViewRows(traits, "Items.Data");
                if (rows != null && rows.Count >= 4)
                {
                    sd.Name = rows[0].SubItems.FirstOrDefault() ?? sd.Name;
                    sd.Race = rows[1].SubItems.FirstOrDefault() ?? sd.Race;
                    sd.Klass = rows[2].SubItems.FirstOrDefault() ?? sd.Klass;
                    if (int.TryParse(rows[3].SubItems.FirstOrDefault() ?? "1", out int lv)) sd.Level = lv;
                }
                sd.Passkey = IntProp(traits, "Tag");
            }

            if (byName.TryGetValue("Stats", out var stats))
            {
                var rows = ListViewRows(stats, "Items.Data");
                var names = new[] { "STR", "CON", "DEX", "INT", "WIS", "CHA", "HP Max", "MP Max" };
                if (rows != null)
                {
                    for (int i = 0; i < names.Length && i < rows.Count; i++)
                    {
                        if (int.TryParse(rows[i].SubItems.FirstOrDefault() ?? "0", out int v)) sd.Stats[names[i]] = v;
                    }
                }
                sd.Motto = StringProp(stats, "Hint");
            }

            if (byName.TryGetValue("ExpBar", out var exp)) { sd.Experience = IntProp(exp, "Position"); }

            if (byName.TryGetValue("Spells", out var spells))
            {
                var rows = ListViewRows(spells, "Items.Data");
                if (rows != null) sd.Spells = rows.Select(r => new SpellEntry { Name = r.Caption, Level = r.SubItems.FirstOrDefault() ?? "" }).ToList();
                sd.HostName = StringProp(spells, "Hint");
            }

            if (byName.TryGetValue("Equips", out var equips))
            {
                var rows = ListViewRows(equips, "Items.Data");
                if (rows != null) sd.Equips = rows.Select(r => (r.Caption + (r.SubItems.FirstOrDefault() is string s && !string.IsNullOrEmpty(s) ? " " + r.SubItems.First() : ""))).ToList();
                sd.HostAddr = StringProp(equips, "Hint");
            }

            if (byName.TryGetValue("Inventory", out var inv))
            {
                var rows = ListViewRows(inv, "Items.Data");
                if (rows != null)
                {
                    sd.Inventory = rows.Select(r => r.Caption + (r.SubItems.FirstOrDefault() is string ss && !string.IsNullOrEmpty(ss) ? (" x" + ss) : "")).ToList();
                    sd.InventoryItems = rows.Select(r => (r.Caption, int.TryParse(r.SubItems.FirstOrDefault() ?? "0", out int q) ? q : 0)).ToList();
                }
                sd.Login = StringProp(inv, "Hint");
            }

            if (byName.TryGetValue("Quests", out var quests))
            {
                var rows = ListViewRows(quests, "Items.Data");
                if (rows != null) sd.Quests = rows.Select(r => r.Caption).ToList();
            }

            if (byName.TryGetValue("Plots", out var plots))
            {
                var rows = ListViewRows(plots, "Items.Data");
                if (rows != null) sd.Plots = rows.Select(r => r.Caption).ToList();
            }

            if (byName.TryGetValue("Kill", out var kill)) sd.TaskProgress = 0;

            return sd;
        }

        // ---------- compression helpers ----------
        private static byte[] CompressData(byte[] data)
        {
            using var input = new MemoryStream(data);
            using var output = new MemoryStream();
            using (var gzip = new GZipStream(output, CompressionMode.Compress)) input.CopyTo(gzip);
            return output.ToArray();
        }

        private static byte[] DecompressData(byte[] data)
        {
            using var input = new MemoryStream(data);
            using var output = new MemoryStream();
            using (var gzip = new GZipStream(input, CompressionMode.Decompress)) gzip.CopyTo(output);
            return output.ToArray();
        }

        private class SaveGameData 
        { 
            [JsonPropertyName("character")] public CharacterData? Character { get; set; } 
            [JsonPropertyName("saveTime")] public DateTime SaveTime { get; set; } 
            [JsonPropertyName("version")] public int Version { get; set; } 
        }

        public static bool IsValidSaveFile(string filePath)
        {
            if (!File.Exists(filePath)) return false;
            try
            {
                using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                if (fs.Length < 9) return false;
                byte[] signatureBytes = new byte[SaveSignature.Length]; 
                int read = fs.Read(signatureBytes, 0, signatureBytes.Length);
                if (read != signatureBytes.Length) return false;
                string signature = Encoding.ASCII.GetString(signatureBytes);
                return signature == SaveSignature;
            }
            catch { return false; }
        }

        public static string GetCharacterName(string filePath)
        {
            try { var character = LoadGame(filePath); return character.Name; } catch { return Path.GetFileNameWithoutExtension(filePath); }
        }
    }
}
