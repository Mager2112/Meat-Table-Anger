// This is a personal academic project. Dear PVS-Studio, please check it.
// PVS-Studio Static Code Analyzer for C, C++, C#, and Java: https://pvs-studio.com
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;


namespace Lang_Form
{
    public partial class LoginForm : Form
    {
        private Dictionary<string, User> users;
        private string usersFilePath = "users.json";

        public User CurrentUser { get; private set; }
        public LoginForm()
        {
            InitializeComponent();
            LoadUsers();
        }
        // Загрузка пользователей из файла
        private void LoadUsers()
        {
            try
            {
                if (File.Exists(usersFilePath))
                {
                    string json = File.ReadAllText(usersFilePath);
                    users = JsonSerializer.Deserialize<Dictionary<string, User>>(json);
                }
                else
                {
                    users = new Dictionary<string, User>();
                    /*users = new Dictionary<string, User>();
                    // Создаём тестового администратора
                    users["admin"] = new User("admin", "admin123", UserRole.Admin);
                    SaveUsers();*/
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                users = new Dictionary<string, User>();
            }
        }
        // Сохранение пользователей в файл
        private void SaveUsers()
        {
            try
            {
                string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(usersFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения пользователей: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (users == null)
            {
                users = new Dictionary<string, User>();
            }

            string login = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                messageLabel.Text = "Заполните все поля!";
                return;
            }

            if (login.Length < 3)
            {
                messageLabel.Text = "Логин должен быть не менее 3 символов!";
                return;
            }

            if (password.Length < 4)
            {
                messageLabel.Text = "Пароль должен быть не менее 4 символов!";
                return;
            }

            if (users.ContainsKey(login))
            {
                messageLabel.Text = "Пользователь уже существует!";
                return;
            }

            // Создаём нового пользователя
            try
            {
                users[login] = new User(login, password/*, UserRole.Student*/);
                SaveUsers();
                messageLabel.Text = "Регистрация успешна! Теперь войдите.";

                // Очищаем поля для входа
                passwordTextBox.Text = "";
            }
            catch (Exception ex)
            {
                messageLabel.Text = $"Ошибка регистрации: {ex.Message}";
            }
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            if (users == null)
            {
                messageLabel.Text = "Ошибка загрузки пользователей!";
                return;
            }
            string login = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                messageLabel.Text = "Заполните все поля!";
                return;
            }

            if (users.ContainsKey(login))
            {
                User user = users[login];

                // Проверка пароля
                if (user.Password == password)
                {
                   /* // Проверка целостности данных
                    if (!user.VerifyIntegrity())
                    {
                        messageLabel.Text = "Ошибка целостности данных!";
                        return;
                    }

                    // Проверка активности аккаунта
                    if (!user.IsActive)
                    {
                        messageLabel.Text = "Аккаунт заблокирован!";
                        return;
                    }*/

                    CurrentUser = user;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    messageLabel.Text = "Неверный пароль!";
                }
            }
            else
            {
                messageLabel.Text = "Пользователь не найден!";
            }
        }
        // Enter в поле пароля - попытка входа
        private void passwordTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                loginButton_Click(sender, e);
            }
        }

        // Обработчик кнопки отмены
        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void loginTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
