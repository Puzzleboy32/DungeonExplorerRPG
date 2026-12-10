namespace FinalProject
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblName = new Label();
            txtPlayerName = new TextBox();
            lblClass = new Label();
            cmbClass = new ComboBox();
            btnCreate = new Button();
            lblXp = new Label();
            lblHealth = new Label();
            chkHardMode = new CheckBox();
            btnFight = new Button();
            btnHeal = new Button();
            lblLog = new Label();
            lstBattleLog = new ListBox();
            btnSave = new Button();
            btnLoad = new Button();
            btnOpenStats = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(273, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(240, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Dungeon Explorer RPG";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(283, 59);
            lblName.Name = "lblName";
            lblName.Size = new Size(77, 15);
            lblName.TabIndex = 1;
            lblName.Text = "Player Name:";
            // 
            // txtPlayerName
            // 
            txtPlayerName.Location = new Point(382, 56);
            txtPlayerName.Name = "txtPlayerName";
            txtPlayerName.Size = new Size(100, 23);
            txtPlayerName.TabIndex = 2;
            // 
            // lblClass
            // 
            lblClass.AutoSize = true;
            lblClass.Location = new Point(283, 89);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(80, 15);
            lblClass.TabIndex = 3;
            lblClass.Text = "Choose Class:";
            // 
            // cmbClass
            // 
            cmbClass.FormattingEnabled = true;
            cmbClass.Location = new Point(382, 85);
            cmbClass.Name = "cmbClass";
            cmbClass.Size = new Size(100, 23);
            cmbClass.TabIndex = 4;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(319, 121);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(113, 23);
            btnCreate.TabIndex = 5;
            btnCreate.Text = "Create Character";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // lblXp
            // 
            lblXp.AutoSize = true;
            lblXp.Location = new Point(345, 147);
            lblXp.Name = "lblXp";
            lblXp.Size = new Size(33, 15);
            lblXp.TabIndex = 6;
            lblXp.Text = "XP: 0";
            // 
            // lblHealth
            // 
            lblHealth.AutoSize = true;
            lblHealth.Location = new Point(239, 147);
            lblHealth.Name = "lblHealth";
            lblHealth.Size = new Size(35, 15);
            lblHealth.TabIndex = 7;
            lblHealth.Text = "HP: 0";
            // 
            // chkHardMode
            // 
            chkHardMode.AutoSize = true;
            chkHardMode.Location = new Point(455, 147);
            chkHardMode.Name = "chkHardMode";
            chkHardMode.Size = new Size(86, 19);
            chkHardMode.TabIndex = 8;
            chkHardMode.Text = "Hard Mode";
            chkHardMode.UseVisualStyleBackColor = true;
            // 
            // btnFight
            // 
            btnFight.Location = new Point(239, 195);
            btnFight.Name = "btnFight";
            btnFight.Size = new Size(103, 30);
            btnFight.TabIndex = 9;
            btnFight.Text = "Fight Enemy";
            btnFight.UseVisualStyleBackColor = true;
            btnFight.Click += btnFight_Click;
            // 
            // btnHeal
            // 
            btnHeal.Location = new Point(410, 195);
            btnHeal.Name = "btnHeal";
            btnHeal.Size = new Size(103, 30);
            btnHeal.TabIndex = 10;
            btnHeal.Text = "Heal";
            btnHeal.UseVisualStyleBackColor = true;
            btnHeal.Click += btnHeal_Click;
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Location = new Point(12, 230);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(60, 15);
            lblLog.TabIndex = 11;
            lblLog.Text = "Battle Log";
            // 
            // lstBattleLog
            // 
            lstBattleLog.FormattingEnabled = true;
            lstBattleLog.Location = new Point(2, 248);
            lstBattleLog.Name = "lstBattleLog";
            lstBattleLog.Size = new Size(798, 94);
            lstBattleLog.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(133, 357);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(113, 30);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save Character";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(318, 357);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(114, 30);
            btnLoad.TabIndex = 14;
            btnLoad.Text = "Load Character";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnOpenStats
            // 
            btnOpenStats.Location = new Point(515, 357);
            btnOpenStats.Name = "btnOpenStats";
            btnOpenStats.Size = new Size(114, 30);
            btnOpenStats.TabIndex = 15;
            btnOpenStats.Text = "View Stats";
            btnOpenStats.UseVisualStyleBackColor = true;
            btnOpenStats.Click += btnOpenStats_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 405);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 15);
            lblStatus.TabIndex = 16;
            lblStatus.Text = "Ready.";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnOpenStats);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(lstBattleLog);
            Controls.Add(lblLog);
            Controls.Add(btnHeal);
            Controls.Add(btnFight);
            Controls.Add(chkHardMode);
            Controls.Add(lblHealth);
            Controls.Add(lblXp);
            Controls.Add(btnCreate);
            Controls.Add(cmbClass);
            Controls.Add(lblClass);
            Controls.Add(txtPlayerName);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            Name = "MainForm";
            Text = "Dungeon Explorer RPG";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblName;
        private TextBox txtPlayerName;
        private Label lblClass;
        private ComboBox cmbClass;
        private Button btnCreate;
        private Label lblXp;
        private Label lblHealth;
        private CheckBox chkHardMode;
        private Button btnFight;
        private Button btnHeal;
        private Label lblLog;
        private ListBox lstBattleLog;
        private Button btnSave;
        private Button btnLoad;
        private Button btnOpenStats;
        private Label lblStatus;
    }
}
