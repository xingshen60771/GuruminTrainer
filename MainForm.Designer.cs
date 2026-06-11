namespace GuruminTrainer
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label_ActState = new System.Windows.Forms.Label();
            this.timer_Scanner = new System.Windows.Forms.Timer(this.components);
            this.checkBox_SuperKill = new System.Windows.Forms.CheckBox();
            this.checkBox_God = new System.Windows.Forms.CheckBox();
            this.checkBox_DrillImmunity = new System.Windows.Forms.CheckBox();
            this.groupBox_MiniGame = new System.Windows.Forms.GroupBox();
            this.checkBox_LaserDodg = new System.Windows.Forms.CheckBox();
            this.checkBox_RockCrush = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.checkBox_MoleCombo = new System.Windows.Forms.CheckBox();
            this.checkBox_TimePause = new System.Windows.Forms.CheckBox();
            this.checkBox_Football = new System.Windows.Forms.CheckBox();
            this.button_AddMoney = new System.Windows.Forms.Button();
            this.button_AddFragment = new System.Windows.Forms.Button();
            this.button_MaximizeConsumables = new System.Windows.Forms.Button();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox_MiniGame.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // label_ActState
            // 
            this.label_ActState.AutoSize = true;
            this.label_ActState.Location = new System.Drawing.Point(12, 353);
            this.label_ActState.Name = "label_ActState";
            this.label_ActState.Size = new System.Drawing.Size(55, 15);
            this.label_ActState.TabIndex = 0;
            this.label_ActState.Text = "label1";
            // 
            // timer_Scanner
            // 
            this.timer_Scanner.Interval = 1000;
            this.timer_Scanner.Tick += new System.EventHandler(this.timer_Scanner_Tick);
            // 
            // checkBox_SuperKill
            // 
            this.checkBox_SuperKill.AutoSize = true;
            this.checkBox_SuperKill.Location = new System.Drawing.Point(294, 21);
            this.checkBox_SuperKill.Name = "checkBox_SuperKill";
            this.checkBox_SuperKill.Size = new System.Drawing.Size(89, 19);
            this.checkBox_SuperKill.TabIndex = 1;
            this.checkBox_SuperKill.Text = "一击必杀";
            this.checkBox_SuperKill.UseVisualStyleBackColor = true;
            this.checkBox_SuperKill.CheckedChanged += new System.EventHandler(this.checkBox_SuperKill_CheckedChanged);
            // 
            // checkBox_God
            // 
            this.checkBox_God.AutoSize = true;
            this.checkBox_God.Location = new System.Drawing.Point(294, 46);
            this.checkBox_God.Name = "checkBox_God";
            this.checkBox_God.Size = new System.Drawing.Size(119, 19);
            this.checkBox_God.TabIndex = 2;
            this.checkBox_God.Text = "免疫所有伤害";
            this.checkBox_God.UseVisualStyleBackColor = true;
            this.checkBox_God.CheckedChanged += new System.EventHandler(this.checkBox_God_CheckedChanged);
            // 
            // checkBox_DrillImmunity
            // 
            this.checkBox_DrillImmunity.AutoSize = true;
            this.checkBox_DrillImmunity.Location = new System.Drawing.Point(294, 71);
            this.checkBox_DrillImmunity.Name = "checkBox_DrillImmunity";
            this.checkBox_DrillImmunity.Size = new System.Drawing.Size(104, 19);
            this.checkBox_DrillImmunity.TabIndex = 3;
            this.checkBox_DrillImmunity.Text = "钻头不降级";
            this.checkBox_DrillImmunity.UseVisualStyleBackColor = true;
            this.checkBox_DrillImmunity.CheckedChanged += new System.EventHandler(this.checkBox_DrillImmunity_CheckedChanged);
            // 
            // groupBox_MiniGame
            // 
            this.groupBox_MiniGame.Controls.Add(this.checkBox_LaserDodg);
            this.groupBox_MiniGame.Controls.Add(this.checkBox_RockCrush);
            this.groupBox_MiniGame.Controls.Add(this.label2);
            this.groupBox_MiniGame.Controls.Add(this.checkBox_MoleCombo);
            this.groupBox_MiniGame.Controls.Add(this.checkBox_TimePause);
            this.groupBox_MiniGame.Controls.Add(this.checkBox_Football);
            this.groupBox_MiniGame.Location = new System.Drawing.Point(294, 105);
            this.groupBox_MiniGame.Name = "groupBox_MiniGame";
            this.groupBox_MiniGame.Size = new System.Drawing.Size(328, 229);
            this.groupBox_MiniGame.TabIndex = 4;
            this.groupBox_MiniGame.TabStop = false;
            this.groupBox_MiniGame.Text = "小游戏修改";
            // 
            // checkBox_LaserDodg
            // 
            this.checkBox_LaserDodg.AutoSize = true;
            this.checkBox_LaserDodg.Location = new System.Drawing.Point(17, 72);
            this.checkBox_LaserDodg.Name = "checkBox_LaserDodg";
            this.checkBox_LaserDodg.Size = new System.Drawing.Size(164, 19);
            this.checkBox_LaserDodg.TabIndex = 7;
            this.checkBox_LaserDodg.Text = "激光躲避数自动增加";
            this.checkBox_LaserDodg.UseVisualStyleBackColor = true;
            this.checkBox_LaserDodg.CheckedChanged += new System.EventHandler(this.checkBox_LaserDodg_CheckedChanged);
            // 
            // checkBox_RockCrush
            // 
            this.checkBox_RockCrush.AutoSize = true;
            this.checkBox_RockCrush.Location = new System.Drawing.Point(17, 22);
            this.checkBox_RockCrush.Name = "checkBox_RockCrush";
            this.checkBox_RockCrush.Size = new System.Drawing.Size(149, 19);
            this.checkBox_RockCrush.TabIndex = 6;
            this.checkBox_RockCrush.Text = "敌方碎石我方得分";
            this.checkBox_RockCrush.UseVisualStyleBackColor = true;
            this.checkBox_RockCrush.CheckedChanged += new System.EventHandler(this.checkBox_RockCrush_CheckedChanged);
            // 
            // label2
            // 
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(18, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(236, 74);
            this.label2.TabIndex = 5;
            this.label2.Text = "PS：打地鼠时候不建议同时连击地鼠和暂停时间，以免引发未知的游戏闪退";
            // 
            // checkBox_MoleCombo
            // 
            this.checkBox_MoleCombo.AutoSize = true;
            this.checkBox_MoleCombo.Location = new System.Drawing.Point(17, 47);
            this.checkBox_MoleCombo.Name = "checkBox_MoleCombo";
            this.checkBox_MoleCombo.Size = new System.Drawing.Size(104, 19);
            this.checkBox_MoleCombo.TabIndex = 4;
            this.checkBox_MoleCombo.Text = "无限打地鼠";
            this.checkBox_MoleCombo.UseVisualStyleBackColor = true;
            this.checkBox_MoleCombo.CheckedChanged += new System.EventHandler(this.checkBox_MoleCombo_CheckedChanged);
            // 
            // checkBox_TimePause
            // 
            this.checkBox_TimePause.AutoSize = true;
            this.checkBox_TimePause.Location = new System.Drawing.Point(17, 122);
            this.checkBox_TimePause.Name = "checkBox_TimePause";
            this.checkBox_TimePause.Size = new System.Drawing.Size(187, 19);
            this.checkBox_TimePause.TabIndex = 3;
            this.checkBox_TimePause.Text = "打地鼠/足球赛时间暂停";
            this.checkBox_TimePause.UseVisualStyleBackColor = true;
            this.checkBox_TimePause.CheckedChanged += new System.EventHandler(this.checkBox_TimePause_CheckedChanged);
            // 
            // checkBox_Football
            // 
            this.checkBox_Football.AutoSize = true;
            this.checkBox_Football.Location = new System.Drawing.Point(17, 97);
            this.checkBox_Football.Name = "checkBox_Football";
            this.checkBox_Football.Size = new System.Drawing.Size(149, 19);
            this.checkBox_Football.TabIndex = 2;
            this.checkBox_Football.Text = "敌方进球我方得分";
            this.checkBox_Football.UseVisualStyleBackColor = true;
            this.checkBox_Football.CheckedChanged += new System.EventHandler(this.checkBox_Football_CheckedChanged);
            // 
            // button_AddMoney
            // 
            this.button_AddMoney.Location = new System.Drawing.Point(294, 353);
            this.button_AddMoney.Name = "button_AddMoney";
            this.button_AddMoney.Size = new System.Drawing.Size(134, 52);
            this.button_AddMoney.TabIndex = 5;
            this.button_AddMoney.Text = "给我1000块钱";
            this.button_AddMoney.UseVisualStyleBackColor = true;
            this.button_AddMoney.Click += new System.EventHandler(this.button_AddMoney_Click);
            // 
            // button_AddFragment
            // 
            this.button_AddFragment.Location = new System.Drawing.Point(434, 353);
            this.button_AddFragment.Name = "button_AddFragment";
            this.button_AddFragment.Size = new System.Drawing.Size(134, 52);
            this.button_AddFragment.TabIndex = 6;
            this.button_AddFragment.Text = "给我100装备碎片";
            this.button_AddFragment.UseVisualStyleBackColor = true;
            this.button_AddFragment.Click += new System.EventHandler(this.button_AddFragment_Click);
            // 
            // button_MaximizeConsumables
            // 
            this.button_MaximizeConsumables.Location = new System.Drawing.Point(574, 353);
            this.button_MaximizeConsumables.Name = "button_MaximizeConsumables";
            this.button_MaximizeConsumables.Size = new System.Drawing.Size(134, 52);
            this.button_MaximizeConsumables.TabIndex = 7;
            this.button_MaximizeConsumables.Text = "加满所有消耗品";
            this.button_MaximizeConsumables.UseVisualStyleBackColor = true;
            this.button_MaximizeConsumables.Click += new System.EventHandler(this.button_MaximizeConsumables_Click);
            // 
            // pictureBox
            // 
            this.pictureBox.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox.Image")));
            this.pictureBox.Location = new System.Drawing.Point(0, 0);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(263, 331);
            this.pictureBox.TabIndex = 8;
            this.pictureBox.TabStop = false;
            // 
            // label1
            // 
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(386, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 19);
            this.label1.TabIndex = 9;
            this.label1.Text = "(请不要在足球赛开启一击必杀！)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.button_MaximizeConsumables);
            this.Controls.Add(this.button_AddFragment);
            this.Controls.Add(this.button_AddMoney);
            this.Controls.Add(this.groupBox_MiniGame);
            this.Controls.Add(this.checkBox_DrillImmunity);
            this.Controls.Add(this.checkBox_God);
            this.Controls.Add(this.checkBox_SuperKill);
            this.Controls.Add(this.label_ActState);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox_MiniGame.ResumeLayout(false);
            this.groupBox_MiniGame.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_ActState;
        private System.Windows.Forms.Timer timer_Scanner;
        private System.Windows.Forms.CheckBox checkBox_SuperKill;
        private System.Windows.Forms.CheckBox checkBox_God;
        private System.Windows.Forms.CheckBox checkBox_DrillImmunity;
        private System.Windows.Forms.GroupBox groupBox_MiniGame;
        private System.Windows.Forms.CheckBox checkBox_Football;
        private System.Windows.Forms.CheckBox checkBox_TimePause;
        private System.Windows.Forms.Button button_AddMoney;
        private System.Windows.Forms.Button button_AddFragment;
        private System.Windows.Forms.CheckBox checkBox_MoleCombo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox checkBox_RockCrush;
        private System.Windows.Forms.Button button_MaximizeConsumables;
        private System.Windows.Forms.CheckBox checkBox_LaserDodg;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Label label1;
    }
}

