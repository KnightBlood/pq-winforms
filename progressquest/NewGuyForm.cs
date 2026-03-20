using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace progressquest
{
    public partial class NewGuyForm : Form
    {
        private List<int[]> FRollHistory = new List<int[]>();  // 保存每次投骰的属性值数组
        private Random random = new Random();
        private Label[] statControls = new Label[6];
        private int[] statValues = new int[6];
        private List<string> races = new List<string>();
        private List<string> classes = new List<string>();

        public CharacterData Character { get; private set; } = new CharacterData();

        public NewGuyForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // 初始化 statControls 数组 - 将控件映射到索引
            statControls[0] = STR;
            statControls[1] = CON;
            statControls[2] = DEX;
            statControls[3] = INT;
            statControls[4] = WIS;
            statControls[5] = CHA;

            // 绑定事件
            Reroll.Click += Reroll_Click;
            Unroll.Click += Unroll_Click;
            Sold.Click += Sold_Click;
            GenButton.Click += GenButton_Click;

            // 初始投骰
            RollEm();
        }

        /// <summary>
        /// 通过窗口 ShowModal 打开并返回用户是否确认
        /// </summary>
        public bool Go()
        {
            return ShowDialog() == DialogResult.OK;
        }

        /// <summary>
        /// 投骰属性
        /// </summary>
        private void RollEm()
        {
            // 保存当前属性值到历史记录
            int[] currentRoll = new int[6];
            for (int i = 0; i < 6; i++)
            {
                currentRoll[i] = statValues[i];
            }
            FRollHistory.Insert(0, currentRoll);

            // 投六个属性（3d6 格式）- 对应 Delphi 的 Roll 函数
            for (int i = 0; i < 6; i++)
            {
                statValues[i] = 3 + random.Next(6) + random.Next(6) + random.Next(6);
                statControls[i].Text = statValues[i].ToString();
                statControls[i].Tag = statValues[i];  // 保存 Tag 用于存档
            }

            UpdateTotal();
            Unroll.Enabled = FRollHistory.Count > 1;
        }

        private void UpdateTotal()
        {
            int total = statValues.Sum();
            Total.Text = total.ToString();

            // 根据总值改变颜色（对应 Delphi 版本）
            if (total >= (63 + 18))
                Total.BackColor = Color.Red;  // clRed
            else if (total > (4 * 18))
                Total.BackColor = Color.Yellow;  // clYellow
            else if (total <= (63 - 18))
                Total.BackColor = Color.Gray;  // clGray
            else if (total < (3 * 18))
                Total.BackColor = Color.Silver;  // clSilver
            else
                Total.BackColor = Color.White;
        }

        /// <summary>
        /// 重新投骰
        /// </summary>
        private void Reroll_Click(object? sender, EventArgs e)
        {
            RollEm();
        }

        /// <summary>
        /// 撤销上次投骰
        /// </summary>
        private void Unroll_Click(object? sender, EventArgs e)
        {
            if (FRollHistory.Count > 1)
            {
                // 移除当前投骰
                FRollHistory.RemoveAt(0);
                
                // 恢复上一次的属性值
                int[] previousRoll = FRollHistory[0];
                for (int i = 0; i < 6; i++)
                {
                    statValues[i] = previousRoll[i];
                    statControls[i].Text = statValues[i].ToString();
                    statControls[i].Tag = statValues[i];
                }

                UpdateTotal();
                Unroll.Enabled = FRollHistory.Count > 1;
            }
        }

        /// <summary>
        /// 创建角色 - 对应 Delphi 的 SoldClick
        /// </summary>
        private void Sold_Click(object? sender, EventArgs e)
        {
            string characterName = NameInput?.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(characterName))
            {
                MessageBox.Show("Please enter a character name!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 获取选定的种族和职业
            int raceIdx = GetSelectedIndex(Race);
            int classIdx = GetSelectedIndex(Klass);
            
            string selectedRace = raceIdx >= 0 && raceIdx < K.Races.Count ? K.Races[raceIdx] : "Unknown";
            string selectedClass = classIdx >= 0 && classIdx < K.Klasses.Count ? K.Klasses[classIdx] : "Unknown";

            // 创建角色数据
            Character = new CharacterData
            {
                Name = characterName,
                Race = selectedRace,
                Klass = selectedClass,
                Level = 1,
                HitPoints = 10 + statValues[1] / 2,  // CON 影响 HP
                HitPointsMax = 10 + statValues[1] / 2,
                MagicPoints = 5 + statValues[3] / 2,  // INT 影响 MP
                MagicPointsMax = 5 + statValues[3] / 2
            };

            // 设置属性 - 使用 Tag 保存原始值
            for (int i = 0; i < 6; i++)
            {
                string statName = i switch
                {
                    0 => "STR",
                    1 => "CON",
                    2 => "DEX",
                    3 => "INT",
                    4 => "WIS",
                    5 => "CHA",
                    _ => ""
                };
                Character.Stats[statName] = (int)(statControls[i].Tag ?? statValues[i]);
            }

            // 在线功能：检查是否有服务器地址
            // TODO: 需要从 MainForm 获取主机信息
            string hostAddr = ""; // MainForm.Instance?.GetHostAddr() ?? "";
            
            if (string.IsNullOrEmpty(hostAddr))
            {
                // 单机模式，直接确认
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // 在线模式，提交到服务器
                SubmitCharacterToServer(characterName, selectedRace, selectedClass, hostAddr);
            }
        }

        /// <summary>
        /// 生成随机名称
        /// </summary>
        private void GenButton_Click(object? sender, EventArgs e)
        {
            string generatedName = GenerateName();
            if (NameInput != null)
                NameInput.Text = generatedName;
        }

        private int GetSelectedIndex(GroupBox group)
        {
            if (group == null) return -1;
            
            int index = 0;
            foreach (Control ctrl in group.Controls)
            {
                if (ctrl is RadioButton rb && rb.Checked)
                    return index;
                if (ctrl is RadioButton)
                    index++;
            }
            return 0;
        }

        /// <summary>
        /// 生成随机 RPG 风格的名称
        /// 对应 Delphi 版本的 GenerateName 函数
        /// </summary>
        private static string GenerateName()
        {
            Random random = new Random();
            string[] starts = "br|cr|dr|fr|gr|j|kr|l|m|n|pr||||r|sh|tr|v|wh|x|y|z".Split('|');
            string[] middles = "a|a|e|e|i|i|o|o|u|u|ae|ie|oo|ou".Split('|');
            string[] ends = "b|ck|d|g|k|m|n|p|t|v|x|z".Split('|');

            string result = "";
            for (int i = 0; i < 6; i++)
            {
                int mod = i % 3;
                string part = mod switch
                {
                    0 => starts[random.Next(starts.Length)],
                    1 => middles[random.Next(middles.Length)],
                    _ => ends[random.Next(ends.Length)]
                };
                result += part;
            }
            
            if (result.Length > 0)
                result = char.ToUpper(result[0]) + result.Substring(1);
            
            return result;
        }

        /// <summary>
        /// 提交角色到服务器（在线功能）
        /// </summary>
        private async void SubmitCharacterToServer(string name, string race, string klass, string hostAddr)
        {
            // TODO: 实现 HTTP 客户端提交
            // 参考 Delphi 版本：DownloadString(url + args)
            // url = hostAddr
            // args = "cmd=create&name=" + UrlEncode(name) + "&realm=" + UrlEncode(hostName) + RevString
            
            try
            {
                this.Cursor = Cursors.WaitCursor;
                
                // 模拟网络延迟
                await Task.Delay(100);
                
                // TODO: 实际应该调用 HttpClient
                // var response = await HttpClient.DownloadString(url + args);
                // ParseSoldResponse(response);
                
                // 暂时作为单机模式处理
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to server: {ex.Message}", "Network Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// 解析服务器响应
        /// </summary>
        private void ParseSoldResponse(string body)
        {
            // TODO: 实现响应解析
            // Delphi 格式：ok|passkey|...
            string[] parts = body.Split('|');
            if (parts.Length > 0 && parts[0].ToLower() == "ok")
            {
                // 成功，设置 passkey 等
                // MainForm.Instance?.SetPasskey(parts[1]);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(body, "Server Response", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
