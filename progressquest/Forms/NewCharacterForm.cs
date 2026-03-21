using System;
using System.Drawing;
using System.Windows.Forms;
using progressquest.Core;

namespace progressquest.Forms
{
    /// <summary>
    /// 创建角色窗体
    /// 移植自 Delphi NewGuy.pas
    /// </summary>
    public partial class NewCharacterForm : Form
    {
        public string CharacterName { get; private set; } = "";
        public string CharacterRace { get; private set; } = "";
        public string CharacterKlass { get; private set; } = "";
        public Dictionary<string, int> CharacterStats { get; private set; } = new();
        
        public NewCharacterForm()
        {
            InitializeComponent();
            InitializeRaceList();
            InitializeKlassList();
            RollEm(); // 初始化属性值
        }

        #region Event Handlers

        private void RerollClick(object sender, EventArgs e)
        {
            OldRolls.Items.Add(RandSeed.ToString());
            Unroll.Enabled = true;
            RollEm();
        }

        private void UnrollClick(object sender, EventArgs e)
        {
            if (OldRolls.Items.Count > 0)
            {
                RandSeed = int.Parse(OldRolls.Items[0].ToString());
                OldRolls.Items.RemoveAt(0);
                Unroll.Enabled = OldRolls.Items.Count > 0;
                RollEm();
            }
        }

        private void SoldClick(object sender, EventArgs e)
        {
            // 保存角色数据
            CharacterName = NameEdit.Text;
            CharacterRace = RaceList.SelectedItem?.ToString() ?? "";
            CharacterKlass = KlassList.SelectedItem?.ToString() ?? "";
            
            // 保存属性值
            CharacterStats["STR"] = GetStatValue(STR);
            CharacterStats["CON"] = GetStatValue(CON);
            CharacterStats["DEX"] = GetStatValue(DEX);
            CharacterStats["INT"] = GetStatValue(INT);
            CharacterStats["WIS"] = GetStatValue(WIS);
            CharacterStats["CHA"] = GetStatValue(CHA);
            
            // For offline play, just accept
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void GenClick(object sender, EventArgs e)
        {
            NameEdit.Text = Utilities.GenerateName();
        }

        #endregion

        #region Public Methods

        public bool Go()
        {
            Tag = 1;
            return ShowDialog() == DialogResult.OK;
        }

        #endregion

        #region Private Methods

        private int RandSeed { get; set; }

        private void InitializeRaceList()
        {
            RaceList.Items.Clear();
            RaceList.Items.AddRange(Models.GameData.Races);
        }

        private void InitializeKlassList()
        {
            KlassList.Items.Clear();
            KlassList.Items.AddRange(Models.GameData.Klasses);
        }

        private void RollEm()
        {
            RandSeed = new Random().Next();
            Random rand = new Random(RandSeed);

            RollStat(STR, rand);
            RollStat(CON, rand);
            RollStat(DEX, rand);
            RollStat(INT, rand);
            RollStat(WIS, rand);
            RollStat(CHA, rand);

            int total = GetStatValue(STR) + GetStatValue(CON) + GetStatValue(DEX) +
                       GetStatValue(INT) + GetStatValue(WIS) + GetStatValue(CHA);
            
            Total.Text = total.ToString();
            
            if (total >= (63 + 18))
                Total.BackColor = System.Drawing.Color.Red;
            else if (total > (4 * 18))
                Total.BackColor = System.Drawing.Color.Yellow;
            else if (total <= (63 - 18))
                Total.BackColor = System.Drawing.Color.Gray;
            else if (total < (3 * 18))
                Total.BackColor = System.Drawing.Color.Silver;
            else
                Total.BackColor = System.Drawing.Color.White;
        }

        private void RollStat(Panel stat, Random rand)
        {
            int value = 3 + rand.Next(6) + rand.Next(6) + rand.Next(6);
            stat.Text = value.ToString();
            stat.Tag = value;
            // 强制 Panel 重绘以显示 Text
            stat.Invalidate();
        }

        private int GetStatValue(Panel stat)
        {
            return (int)(stat.Tag ?? 0);
        }

        private void StatPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel != null && panel.Text != null)
            {
                using (var brush = new System.Drawing.SolidBrush(panel.ForeColor))
                {
                    var format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    e.Graphics.DrawString(panel.Text, panel.Font, brush, panel.ClientRectangle, format);
                }
            }
        }

        #endregion
    }
}
