// This is a personal academic project. Dear PVS-Studio, please check it.
// PVS-Studio Static Code Analyzer for C, C++, C#, and Java: https://pvs-studio.com
using System;
using System.Linq;
using System.Windows.Forms;

namespace Lang_Form
{
    public partial class AchievementForm : Form
    {
        private User user;

        public AchievementForm(User user)
        {
            InitializeComponent();
            this.user = user;
            LoadAchievements();
        }

        private void LoadAchievements()
        {
            achievementsListBox.Items.Clear();

            if (user.Achievements.Any())
            {
                foreach (var achievement in user.Achievements.OrderBy(a => a.DateEarned))
                {
                    achievementsListBox.Items.Add(
                        $"{achievement.Name} - {achievement.Description} ({achievement.DateEarned:dd.MM.yyyy})");
                }
            }
            else
            {
                achievementsListBox.Items.Add("Достижений пока нет!");
            }

            // Показываем прогресс
            streakLabel.Text = $"Текущая серия правильных ответов: {user.CurrentStreak}";
            totalCorrectLabel.Text = $"Всего правильных ответов: {user.TotalCorrectAnswers}";
            totalGamesLabel.Text = $"Всего игр: {user.TotalGames}";
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}