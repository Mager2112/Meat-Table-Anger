// This is a personal academic project. Dear PVS-Studio, please check it.
// PVS-Studio Static Code Analyzer for C, C++, C#, and Java: https://pvs-studio.com
namespace Lang_Form
{
    partial class AchievementForm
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
            this.achievementsListBox = new System.Windows.Forms.ListBox();
            this.streakLabel = new System.Windows.Forms.Label();
            this.totalCorrectLabel = new System.Windows.Forms.Label();
            this.totalGamesLabel = new System.Windows.Forms.Label();
            this.exitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // achievementsListBox
            // 
            this.achievementsListBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.achievementsListBox.FormattingEnabled = true;
            this.achievementsListBox.ItemHeight = 15;
            this.achievementsListBox.Location = new System.Drawing.Point(0, 0);
            this.achievementsListBox.Name = "achievementsListBox";
            this.achievementsListBox.Size = new System.Drawing.Size(800, 94);
            this.achievementsListBox.TabIndex = 0;
            // 
            // streakLabel
            // 
            this.streakLabel.AutoSize = true;
            this.streakLabel.Location = new System.Drawing.Point(38, 171);
            this.streakLabel.Name = "streakLabel";
            this.streakLabel.Size = new System.Drawing.Size(96, 15);
            this.streakLabel.TabIndex = 1;
            this.streakLabel.Text = "Текущая серия: ";
            // 
            // totalCorrectLabel
            // 
            this.totalCorrectLabel.AutoSize = true;
            this.totalCorrectLabel.Location = new System.Drawing.Point(38, 211);
            this.totalCorrectLabel.Name = "totalCorrectLabel";
            this.totalCorrectLabel.Size = new System.Drawing.Size(127, 15);
            this.totalCorrectLabel.TabIndex = 2;
            this.totalCorrectLabel.Text = "Правильных ответов: ";
            // 
            // totalGamesLabel
            // 
            this.totalGamesLabel.AutoSize = true;
            this.totalGamesLabel.Location = new System.Drawing.Point(38, 247);
            this.totalGamesLabel.Name = "totalGamesLabel";
            this.totalGamesLabel.Size = new System.Drawing.Size(63, 15);
            this.totalGamesLabel.TabIndex = 3;
            this.totalGamesLabel.Text = "Всего игр:";
            // 
            // exitButton
            // 
            this.exitButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.exitButton.Location = new System.Drawing.Point(627, 391);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(144, 37);
            this.exitButton.TabIndex = 4;
            this.exitButton.Text = "Выйти";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // AchievementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.totalGamesLabel);
            this.Controls.Add(this.totalCorrectLabel);
            this.Controls.Add(this.streakLabel);
            this.Controls.Add(this.achievementsListBox);
            this.Name = "AchievementForm";
            this.Text = "AchievementForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox achievementsListBox;
        private System.Windows.Forms.Label streakLabel;
        private System.Windows.Forms.Label totalCorrectLabel;
        private System.Windows.Forms.Label totalGamesLabel;
        private System.Windows.Forms.Button exitButton;
    }
}