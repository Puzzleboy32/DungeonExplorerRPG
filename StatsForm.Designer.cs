namespace FinalProject
{
    partial class StatsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblSummary = new Label();
            lblLogTitle = new Label();
            lstBattleLogCopy = new ListBox();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblSummary
            // 
            lblSummary.BorderStyle = BorderStyle.FixedSingle;
            lblSummary.Location = new Point(201, 9);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(350, 120);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "Character Summary";
            // 
            // lblLogTitle
            // 
            lblLogTitle.AutoSize = true;
            lblLogTitle.Location = new Point(354, 154);
            lblLogTitle.Name = "lblLogTitle";
            lblLogTitle.Size = new Size(60, 15);
            lblLogTitle.TabIndex = 1;
            lblLogTitle.Text = "Battle Log";
            // 
            // lstBattleLogCopy
            // 
            lstBattleLogCopy.FormattingEnabled = true;
            lstBattleLogCopy.Location = new Point(201, 186);
            lstBattleLogCopy.Name = "lstBattleLogCopy";
            lstBattleLogCopy.Size = new Size(350, 184);
            lstBattleLogCopy.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(337, 396);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(107, 29);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // StatsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(lstBattleLogCopy);
            Controls.Add(lblLogTitle);
            Controls.Add(lblSummary);
            Name = "StatsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Character Stats";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSummary;
        private Label lblLogTitle;
        private ListBox lstBattleLogCopy;
        private Button btnClose;
    }
}