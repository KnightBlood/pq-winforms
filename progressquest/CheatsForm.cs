using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace progressquest
{
    /// <summary>
    /// 作弊窗体 - 对应 Delphi 版本的 TCheats
    /// 通过 Ctrl+Shift+C 快捷键激活
    /// </summary>
    public partial class CheatsForm : Form
    {
        private MainForm mainForm;

        public CheatsForm(MainForm owner)
        {
            InitializeComponent();
            mainForm = owner;

            // 绑定事件
            CheatLevel.Click += CheatLevel_Click;
            CheatQuest.Click += CheatQuest_Click;
            CheatPlot.Click += CheatPlot_Click;
            CheatGold.Click += CheatGold_Click;
        }

        private void CheatLevel_Click(object? sender, EventArgs e)
        {
            // 作弊：升级
            mainForm?.CheatLevelUp();
        }

        private void CheatQuest_Click(object? sender, EventArgs e)
        {
            // 作弊：完成任务
            mainForm?.CheatFinishQuest();
        }

        private void CheatPlot_Click(object? sender, EventArgs e)
        {
            // 作弊：完成剧情
            mainForm?.CheatFinishPlot();
        }

        private void CheatGold_Click(object? sender, EventArgs e)
        {
            // 作弊：添加金币
            mainForm?.CheatAddGold();
        }
    }
}
