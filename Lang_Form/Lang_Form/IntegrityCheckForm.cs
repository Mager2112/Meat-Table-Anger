// This is a personal academic project. Dear PVS-Studio, please check it.
// PVS-Studio Static Code Analyzer for C, C++, C#, and Java: https://pvs-studio.com
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Lang_Form
{
    public class DataChangeRecord
    {
        public DateTime ChangeTime { get; set; }
        public string FieldChanged { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string ChangedBy { get; set; } // "system" или "external"
    }
    public partial class IntegrityCheckForm : Form
    {
        private User currentUser;

        public IntegrityCheckForm(User user)
        {
            InitializeComponent();
            this.currentUser = user;
            CheckIntegrity();
        }

        private void CheckIntegrity()
        {
            StringBuilder report = new StringBuilder();
            List<DataChangeRecord> changes = new List<DataChangeRecord>();

            // Проверяем целостность и получаем список изменений
            bool isIntegrityValid = currentUser.VerifyIntegrity(out changes);

            if (isIntegrityValid && !changes.Any())
            {
                report.AppendLine("✅ ЦЕЛОСТНОСТЬ ДАННЫХ СОХРАНЕНА");
                report.AppendLine("=================================");
                report.AppendLine("Все данные пользователя защищены и не изменялись.");
                report.AppendLine($"Контрольная сумма: {currentUser.Checksum.Substring(0, 20)}...");
                report.AppendLine($"Последнее изменение: {currentUser.LastModified:dd.MM.yyyy HH:mm}");

                DisplayReport(report.ToString(), Color.Green);
            }
            else
            {
                report.AppendLine("🚨 ОБНАРУЖЕНО НАРУШЕНИЕ ЦЕЛОСТНОСТИ!");
                report.AppendLine("======================================");
                report.AppendLine($"Обнаружено {changes.Count} изменений:");
                report.AppendLine("");

                // Показываем все изменения
                foreach (var change in changes)
                {
                    report.AppendLine($"📝 {change.FieldChanged}:");
                    report.AppendLine($"   Было: {change.OldValue}");
                    report.AppendLine($"   Стало: {change.NewValue}");
                    report.AppendLine($"   Время: {change.ChangeTime:dd.MM.yyyy HH:mm}");
                    report.AppendLine($"   Источник: {(change.ChangedBy == "external" ? "внешнее изменение" : "система")}");
                    report.AppendLine("");
                }

                /*report.AppendLine("🔧 АВТОМАТИЧЕСКОЕ ВОССТАНОВЛЕНИЕ...");

                DisplayReport(report.ToString(), Color.OrangeRed);

                // Сохраняем историю изменений перед восстановлением
                SaveChangeHistory(changes);

                // Восстанавливаем целостность
                currentUser.UpdateChecksum();
                SaveUserChanges();

                report.AppendLine("✅ ЦЕЛОСТНОСТЬ ВОССТАНОВЛЕНА!");*/
                report.AppendLine($"Новая контрольная сумма: {currentUser.Checksum.Substring(0, 20)}...");

                DisplayReport(report.ToString(), Color.Blue);
            }
        }
        private void SaveChangeHistory(List<DataChangeRecord> changes)
        {
            try
            {
                string historyPath = $"change_history_{currentUser.Login}.json";
                List<DataChangeRecord> allChanges = new List<DataChangeRecord>();

                // Читаем существующую историю, если есть
                if (File.Exists(historyPath))
                {
                    string existingJson = File.ReadAllText(historyPath);
                    allChanges = JsonSerializer.Deserialize<List<DataChangeRecord>>(existingJson) ?? new List<DataChangeRecord>();
                }

                // Добавляем новые изменения
                allChanges.AddRange(changes);

                // Сохраняем обратно
                string updatedJson = JsonSerializer.Serialize(allChanges, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(historyPath, updatedJson);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения истории: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void SaveUserChanges()
        {
            try
            {
                string usersFilePath = "users.json";
                if (File.Exists(usersFilePath))
                {
                    string json = File.ReadAllText(usersFilePath);
                    var users = JsonSerializer.Deserialize<Dictionary<string, User>>(json);

                    if (users != null && users.ContainsKey(currentUser.Login))
                    {
                        // Обновляем пользователя
                        users[currentUser.Login] = currentUser;

                        // Сохраняем обратно
                        string updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(usersFilePath, updatedJson);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayReport(string report, Color color)
        {
            reportTextBox.Text = report;
            reportTextBox.ForeColor = color;
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void CloseButton_Click_1(object sender, EventArgs e) 
        { 
            this.Close(); 
        }
        private void IntegrityCheckForm_Load(object sender, EventArgs e)
        {
            // Автоматически подстраиваем размер окна под содержимое
            this.Height = reportTextBox.Height + 100;
        }
    }
}