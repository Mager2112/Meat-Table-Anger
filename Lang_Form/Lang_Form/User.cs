// This is a personal academic project. Dear PVS-Studio, please check it.
// PVS-Studio Static Code Analyzer for C, C++, C#, and Java: https://pvs-studio.com
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
//using System.Text;

namespace Lang_Form
{
    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }

        // Статистика
        public int TotalGames { get; set; }
        public int TotalCorrectAnswers { get; set; }
        public int TotalWrongAnswers { get; set; }

        // Достижения
        public List<Achievement> Achievements { get; set; }

        // Контроль целостности
        public string Checksum { get; set; }
        public DateTime LastModified { get; set; }

        // Текущая сессия для подсчёта подряд правильных ответов
        [System.Text.Json.Serialization.JsonIgnore]
        public int CurrentStreak { get; set; }

        // Конструктор для сериализации
        public User()
        {
            Achievements = new List<Achievement>();
            IsActive = true;
            Role = UserRole.Student;
        }

        public User(string login, string password, UserRole role = UserRole.Student)
        {
            Login = login;
            Password = password;
            Role = role;
            RegistrationDate = DateTime.Now;
            IsActive = true;
            TotalGames = 0;
            TotalCorrectAnswers = 0;
            TotalWrongAnswers = 0;
            Achievements = new List<Achievement>();
            CurrentStreak = 0;
            LastModified = DateTime.Now;
            Checksum = CalculateChecksum();
        }

        // Метод для вычисления контрольной суммы
        public string CalculateChecksum()
        {
            using (var sha256 = SHA256.Create())
            {
                string data = $"{Login}{Password}{(int)Role}{RegistrationDate:yyyyMMdd}{IsActive}" +
                            $"{TotalGames}{TotalCorrectAnswers}{TotalWrongAnswers}";

                // Добавляем достижения в расчёт хеша
                foreach (var achievement in Achievements.OrderBy(a => a.Name))
                {
                    data += $"{achievement.Name}{achievement.Description}{achievement.DateEarned:yyyyMMdd}";
                }

                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(hash);
            }
        }

        // Проверка целостности данных
        public bool VerifyIntegrity(out List<DataChangeRecord> changes)
        {
            changes = new List<DataChangeRecord>();

            // Создаем временную копию для сравнения
            string currentChecksum = this.Checksum;
            this.Checksum = ""; // Временно убираем контрольную сумму

            string computedChecksum = CalculateChecksum();
            this.Checksum = currentChecksum; // Возвращаем обратно

            // Если контрольные суммы совпадают - изменений нет
            if (currentChecksum == computedChecksum)
            {
                return true;
            }

            // Здесь должна быть логика сравнения полей и заполнения списка changes
            // Для этого нужно хранить предыдущее состояние или использовать другую логику сравнения

            changes.Add(new DataChangeRecord
            {
                ChangeTime = DateTime.Now,
                FieldChanged = "Общие данные",
                OldValue = "Проверьте файл истории",
                NewValue = "Данные изменены внешне",
                ChangedBy = "external"
            });

            return false;
        }
        // Обновление контрольной суммы при изменении данных
        public void UpdateChecksum()
        {
            Checksum = CalculateChecksum();
            LastModified = DateTime.Now;
        }

        // Метод для добавления результата игры
        public void AddGameResult(int correct, int wrong)
        {
            TotalGames++;
            TotalCorrectAnswers += correct;
            TotalWrongAnswers += wrong;

            // Обновляем серию правильных ответов
            if (wrong == 0 && correct > 0)
            {
                CurrentStreak += correct;
            }
            else
            {
                CurrentStreak = 0;
            }

            CheckAchievements();
            UpdateChecksum(); // Обновляем контрольную сумму после изменений
        }

        // Проверка достижений
        private void CheckAchievements()
        {
            CheckAchievement("Первая игра", TotalGames >= 1, "Сыграйте первую игру");
            CheckAchievement("Новичок", TotalCorrectAnswers >= 10, "Дайте 10 правильных ответов");
            CheckAchievement("Опытный игрок", TotalCorrectAnswers >= 25, "Дайте 25 правильных ответов");
            CheckAchievement("Полиглот", TotalCorrectAnswers >= 50, "Дайте 50 правильных ответов");
            CheckAchievement("Мастер", TotalCorrectAnswers >= 100, "Дайте 100 правильных ответов");
            CheckAchievement("Мастер Чиф", TotalCorrectAnswers >= 117, "Дайте 117 правильных ответов");
            CheckAchievement("Без ошибок", CurrentStreak >= 5, "5 правильных ответов подряд");
            CheckAchievement("Идеальная серия", CurrentStreak >= 10, "10 правильных ответов подряд");
            CheckAchievement("Новая игра", TotalGames >= 5, "Сыграйте 5 игр");
            CheckAchievement("Молодая кровь", TotalGames >= 10, "Сыграйте 10 игр");
            CheckAchievement("Ученик", TotalGames >= 25, "Сыграйте 25 игр");
            CheckAchievement("Фанат", TotalGames >= 50, "Сыграйте 50 игр");
            CheckAchievement("Англичанин", TotalGames >= 100, "Сыграйте 100 игр");
        }

        private void CheckAchievement(string name, bool condition, string description)
        {
            if (condition && !Achievements.Exists(a => a.Name == name))
            {
                Achievements.Add(new Achievement(name, description, DateTime.Now));
                UpdateChecksum(); // Обновляем при получении достижения
            }
        }
    }
}