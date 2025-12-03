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

namespace Lang_Form
{

    public partial class Game_Form : Form
    {
        private Dictionary<string, string> vocabulary = new Dictionary<string, string>()
        {
            {"стол", "table"},
            {"кот", "cat"},
            {"дом", "house"},
            {"солнце", "sun"},
            {"яблоко", "apple"},
            {"апельсин", "orange"},
            {"малина", "raspberry"},
            {"клубника", "strawberry"},
            {"ананас", "pinapple" },
            {"машина", "car"},
            {"книга", "book"},
            {"вода", "water"},
            {"маяк", "beacon" },
            {"ореол", "halo" },
            {"злость", "anger" },
            {"рок", "doom" },
            {"бензин", "gas" },
            {"трус", "coward"},
            {"здравствуйте", "hello"},
            {"друг", "friend"},
            {"недруг", "fiend" },
            {"наушники", "headphones"},
            {"место", "place"},
            {"спасибо", "thank you"},
            {"Добро пожаловать", "Welcome"},
            {"ты", "you"},
            {"Я", "me"},
            {"он", "he" },
            {"она", "she" },
            {"оно", "it"},
            {"они", "they"},
            {"мы", "we"},
            {"мужчина", "man"},
            {"женщина", "woman"},
            {"голова", "head"},
            {"кисть руки", "hand"},
            {"рука (целиком)", "arm" },
            {"имя", "name"},
            {"город", "city" },
            {"(маленький) город", "town" },
            {"чашка", "cup"},
            {"стул", "chair"},
            {"быть (являться)", "be"},
            {"иметь (владеть)", "have"},
            {"делать", "do"},
            {"сказать", "say"},
            {"рассказывать", "tell"},
            {"видеть", "see"},
            {"смотреть", "look"},
            {"хотеть", "want"},
            {"использовать", "use"},
            {"работать", "work"},
            {"всегда", "always"},
            {"тогда", "then"},
            {"никогда", "never"},
            {"там", "there"},
            {"сейчас", "now"},
        };

        // Текущее слово, которое нужно перевести
        private string currentRussianWord;
        private string currentEnglishTranslation;

        // Статические счётчики (static), чтобы к ним был доступ из главной формы
        public static int CorrectAnswers = 0;
        public static int WrongAnswers = 0;

        private int currentCorrect = 0;
        private int currentWrong = 0;
        private User currentUser;

        public Game_Form(User user)
        {
            InitializeComponent();
            this.currentUser = user;
        }

        private void fileSystemWatcher1_Changed(object sender, System.IO.FileSystemEventArgs e)
        {

        }
        private void GetNewWord()
        {
            // Генерируем случайное число в пределах от 0 до количества слов в словаре
            Random random = new Random();
            int randomIndex = random.Next(0, vocabulary.Count);
            // Берём слово из словаря по индексу
            // ElementAt(randomIndex) берёт пару "ключ-значение" под номером randomIndex
            currentRussianWord = vocabulary.ElementAt(randomIndex).Key;
            currentEnglishTranslation = vocabulary.ElementAt(randomIndex).Value;
            // Обновляем текст на форме
            questionLabel.Text = $"Переведите слово: {currentRussianWord}";
            // Очищаем поле для ввода и надпись с подсказкой
            answerTextBox.Text = "";
            hintLabel.Text = "";
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            GetNewWord(); // Как только форма загрузилась, сразу получаем первое слово
        }
        private void checkButton_Click(object sender, EventArgs e)
        {
            // Получаем ответ пользователя, убираем лишние пробелы и переводим в нижний регистр
            string userAnswer = answerTextBox.Text.Trim().ToLower();

            // Сравниваем с правильным ответом (тоже в нижнем регистре)
            if (userAnswer == currentEnglishTranslation.ToLower())
            {
                // Если правильно
                currentCorrect++;
                CorrectAnswers++; // Увеличиваем счётчик правильных ответов
                hintLabel.Text = "Правильно!";
                hintLabel.ForeColor = Color.Green; // Меняем цвет текста на зелёный
            }
            else
            {
                // Если неправильно
                currentWrong++;
                WrongAnswers++; // Увеличиваем счётчик неправильных ответов
                hintLabel.Text = $"Неправильно. Правильный ответ: {currentEnglishTranslation}";
                hintLabel.ForeColor = Color.Red; // Меняем цвет текста на красный
            }

            // Ждём немного, чтобы пользователь увидел результат, и даём следующее слово
            // Используем таймер для задержки
            Timer timer = new Timer();
            timer.Interval = 1500; // Задержка в миллисекундах (1.5 секунды)
            timer.Tick += (s, args) =>
            {
                GetNewWord(); // Берём новое слово
                timer.Stop(); // Останавливаем таймер
                timer.Dispose(); // Освобождаем ресурсы
            };
            timer.Start();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AnswerTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void finishButton_Click(object sender, EventArgs e)
        {
            // Сохраняем результаты для пользователя
            currentUser.AddGameResult(currentCorrect, currentWrong);

            // Обновляем статические переменные для главной формы
            CorrectAnswers = currentUser.TotalCorrectAnswers;
            WrongAnswers = currentUser.TotalWrongAnswers;

            this.Close();
        }


    }
}
