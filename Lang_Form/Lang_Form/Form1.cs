// This is a personal academic project. Dear PVS-Studio, please check it.
// PVS-Studio Static Code Analyzer for C, C++, C#, and Java: https://pvs-studio.com
//Пикулин К.М. ИУ8-91 Исследования языков
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lang_Form
{
    public partial class Form1 : Form
    {
        public User CurrentUser { get; private set; }
        public Form1()
        {
            InitializeComponent();
            ShowLoginForm(); // ввод логина

        }
        private void ShowLoginForm()
        {
            LoginForm loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                CurrentUser = loginForm.CurrentUser;
                // ПОКАЗЫВАЕМ ПРОВЕРКУ ЦЕЛОСТНОСТИ ПОСЛЕ ВХОДА
                //ShowIntegrityCheck();
                UpdateUserInfo();
            }
            else
            {
                Application.Exit(); // Если пользователь не вошел, закрываем приложение
            }
        }
        private void ShowIntegrityCheck()
        {
            if (CurrentUser == null)
            {
                IntegrityCheckForm integrityForm = new IntegrityCheckForm(CurrentUser);
                integrityForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Сначала войдите в систему!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void UpdateUserInfo()
        {
            // Обновляем интерфейс с информацией о пользователе
            this.Text = $"Language Learner - {CurrentUser.Login}";
            UpdateStats();
        }

        private void UpdateStats()
        {
            // Обновляем статистику на форме
            resultsLabel.Text = $"Игр: {CurrentUser.TotalGames} | " +
                               $"Правильно: {CurrentUser.TotalCorrectAnswers} | " +
                               $"Неправильно: {CurrentUser.TotalWrongAnswers}";
        }
        private void SaveCurrentUserData()
        {
            try
            {
                // Перезагружаем текущих пользователей
                LoginForm loginForm = new LoginForm();
                var users = LoadUsersFromFile(); // Нужно создать этот метод

                if (users != null && CurrentUser != null)
                {
                    // Обновляем данные текущего пользователя
                    users[CurrentUser.Login] = CurrentUser;

                    // Сохраняем обратно в файл
                    string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText("users.json", json);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}");
            }
        }

        // Метод для загрузки пользователей из файла
        private Dictionary<string, User> LoadUsersFromFile()
        {
            try
            {
                if (File.Exists("users.json"))
                {
                    string json = File.ReadAllText("users.json");
                    return JsonSerializer.Deserialize<Dictionary<string, User>>(json);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}");
            }
            return new Dictionary<string, User>();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonStart(object sender, EventArgs e)
        {
            if (CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в систему!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Game_Form gameForm = new Game_Form(CurrentUser);
            //newForm.Show();
            gameForm.ShowDialog();
            // После игры обновляем статистику
            UpdateStats();
            // Сохраняем данные пользователя после игры
            SaveCurrentUserData();

            // Обновляем статистику на форме
            UpdateUserInfo();
            // Показываем сообщение о новых достижениях
            ShowNewAchievements();
            resultsLabel.Text = $"Правильно: {Game_Form.CorrectAnswers} | Неправильно: {Game_Form.WrongAnswers}";
        }
        private void ShowNewAchievements()
        {
            // Можно добавить проверку на новые достижения и показать сообщение
            if (CurrentUser.Achievements.Any(a => (DateTime.Now - a.DateEarned).TotalMinutes < 1))
            {
                MessageBox.Show("Поздравляем! Вы получили новое достижение!", "Достижение",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void buttonExit(object sender, EventArgs e)
        {
            Application.Exit(); //Выход
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в систему!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Form3 tutorialForm = new Form3();
            tutorialForm.ShowDialog();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в систему!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AchievementForm achievementForm = new AchievementForm(CurrentUser);
            achievementForm.ShowDialog();
        }

        private void CheckIntegrityButton_Click(object sender, EventArgs e)
        {
            if (CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в систему!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IntegrityCheckForm integrityForm = new IntegrityCheckForm(CurrentUser);
            integrityForm.ShowDialog();
        }
    }
}
