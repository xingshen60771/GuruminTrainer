using System;
using System.Drawing;
using System.Windows.Forms;

namespace GuruminTrainer
{
    public partial class Form1 : Form
    {
        // 实例化扫描器和修改核心
        private GameScanner scanner = new GameScanner();
        private TrainerCore core = new TrainerCore();


        // 标记是否已经初始化过核心，防止定时器重复执行
        private bool isCoreInitialized = false;

        /// <summary>
        /// 窗口初始化
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 窗口加载事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            // 置窗口标题
            this.Text = PublicFunction.GetAPPInformation(1); // 获取软件名称

            // 初始化标签状态
            label_ActState.Text = "修改器未激活，等待游戏运行...";
            label_ActState.ForeColor = Color.Red;

            // 开始扫描游戏进程
            timer_Scanner.Start();
        }

        /// <summary>
        /// 时钟周期事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void timer_Scanner_Tick(object sender, EventArgs e)
        {
            if (!scanner.IsGameReady)
            {
                scanner.Scan();
                // 刚刚检测到游戏成功连接的那一瞬间
                if (scanner.IsGameReady)
                {
                    // 初始化修改核心，把进程信息和 DLL 基址交接给 TrainerCore
                    core.Initialize(scanner.GameProcess, scanner.BaseAddress);
                    isCoreInitialized = true;

                    // 解锁界面上的复选框，让玩家可以点击
                    checkBox_SuperKill.Enabled = true;

                    // 更新 UI 状态
                    label_ActState.Text = $"修改器已激活 (当前DLL: {scanner.ActiveModuleName})";
                    label_ActState.ForeColor = System.Drawing.Color.Green;
                }
            }
        }

        /// <summary>
        /// 一击必杀复选框状态改变事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBox_SuperKill_CheckedChanged(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            // 获取当前复选框的状态
            bool isEnabled = checkBox_SuperKill.Checked;

            // 直接调用核心类的一击必杀方法！
            core.SuperKill(isEnabled);
        }

        /// <summary>
        /// 免疫所有伤害复选框状态改变事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBox_God_CheckedChanged(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            // 获取当前复选框的状态
            bool isEnabled = checkBox_God.Checked;

            // 调用免疫所有伤害方法
            core.God(isEnabled);

            // 免疫伤害的同时钻头也不会降级，锁定钻头不降级选项,如果勾选了钻头不降级，需要模拟点击取消

            if (checkBox_DrillImmunity.Checked)
            {
                checkBox_DrillImmunity_CheckedChanged(checkBox_God, EventArgs.Empty);
            }

            // 检查完钻头不降级有没有勾选，就可以更新UI了
            if (checkBox_God.Checked == true)
            {
                checkBox_DrillImmunity.Checked = true;
                checkBox_DrillImmunity.Enabled = false;
            }
            else
            {
                checkBox_DrillImmunity.Enabled = true;
                checkBox_DrillImmunity.Checked = false;
            }
        }


        /// <summary>
        /// 钻头不降级复选框状态改变事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void checkBox_DrillImmunity_CheckedChanged(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            // 获取当前复选框的状态
            bool isEnabled = checkBox_DrillImmunity.Checked;

            // 调用一击必杀方法
            core.DrillImmunity(isEnabled);
        }

        /// <summary>
        /// 足球赛白送分复选框状态改变事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void checkBox_Football_CheckedChanged(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            // 获取当前复选框的状态
            bool isEnabled = checkBox_Football.Checked;

            // 调用足球赛白送分方法
            core.Football(isEnabled);
        }

        /// <summary>
        /// 小游戏时间暂停复选框状态改变事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBox_TimePause_CheckedChanged(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            // 获取当前复选框的状态
            bool isEnabled = checkBox_TimePause.Checked;

            // 调用时间暂停方法
            core.TimePause(isEnabled);
        }

        /// <summary>
        /// 无限打地鼠复选框状态改变事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void checkBox_MoleCombo_CheckedChanged(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            // 获取当前复选框的状态
            bool isEnabled = checkBox_MoleCombo.Checked;

            // 调用无限打地鼠方法
            core.MoleCombo(isEnabled);
        }

        /// <summary>
        /// 碎石我方得分复选框状态改变事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void checkBox_RockCrush_CheckedChanged(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            // 获取当前复选框的状态
            bool isEnabled = checkBox_RockCrush.Checked;

            // 调用碎石我方得分方法
            core.RockCrush(isEnabled);
        }

        /// <summary>
        /// 无限躲激光复选框状态改变事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void checkBox_LaserDodg_CheckedChanged(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            // 获取当前复选框的状态
            bool isEnabled = checkBox_LaserDodg.Checked;

            // 调用无限躲激光方法
            core.LaserDodg(isEnabled);
        }


        /// <summary>
        /// 加1000块钱按钮点击事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void button_AddMoney_Click(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            core.AddMoney(1000); // 每次点击加1000块
        }

        /// <summary>
        /// 加碎片按钮点击事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void button_AddFragment_Click(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            core.AddFragment(100); // 每次点击加100个碎片
        }

        /// <summary>
        /// 最大化消耗品按钮点击事件
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// </summary>
        private void button_MaximizeConsumables_Click(object sender, EventArgs e)
        {
            // 如果底层核心还没准备好，不允许操作
            if (!isCoreInitialized) return;

            core.MaximizeConsumables();// 每次点击最大化消耗品
        }
    }
}


