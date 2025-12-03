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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rulesTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Задаём текст для нашего поля. Используем StringBuilder для эффективности.
            StringBuilder rulesText = new StringBuilder();

            rulesText.AppendLine("КУРС МОЛОДОГО АНГЛИЧАНИНА");
            rulesText.AppendLine("========================\n");

            rulesText.AppendLine("1. ПОРЯДОК СЛОВ В ПРЕДЛОЖЕНИИ");
            rulesText.AppendLine("   Основная схема: Подлежащее + Сказуемое + Дополнение");
            rulesText.AppendLine("   Примеры:");
            rulesText.AppendLine("   - I (я) speak (говорю) English (по-английски).");
            rulesText.AppendLine("   - She (она) reads (читает) a book (книгу).\n");

            rulesText.AppendLine("2. ARTIКЛИ (A, AN, THE)");
            rulesText.AppendLine("   A/AN (неопределённый) - используется, когда мы упоминаем предмет впервые.");
            rulesText.AppendLine("   - This is a book. (Это книга [какая-то, одна из многих]).");
            rulesText.AppendLine("   - I saw an apple. (Я видел яблоко [какое-то]).");
            rulesText.AppendLine("   THE (определённый) - используется, когда мы говорим о конкретном, известном предмете.");
            rulesText.AppendLine("   - The book is interesting. (Та самая книга интересная.)\n");

            rulesText.AppendLine("3. МНОЖЕСТВЕННОЕ ЧИСЛО СУЩЕСТВИТЕЛЬНЫХ");
            rulesText.AppendLine("   Обычно добавляется окончание -S:");
            rulesText.AppendLine("   - cat -> cats, book -> books");
            rulesText.AppendLine("   Исключения:");
            rulesText.AppendLine("   - Если слово оканчивается на -s, -ss, -sh, -ch, -x, -o: добавляем -ES");
            rulesText.AppendLine("     bus -> buses, dish -> dishes, tomato -> tomatoes");
            rulesText.AppendLine("   - Если слово оканчивается на согласную + y: y меняется на i + ES");
            rulesText.AppendLine("     city -> cities, baby -> babies\n");

            rulesText.AppendLine("4. ГЛАГОЛ TO BE (БЫТЬ, НАХОДИТЬСЯ)");
            rulesText.AppendLine("   Настоящее время: ");
            rulesText.AppendLine("   - I am (I'm) [я есть]");
            rulesText.AppendLine("   - You/We/They are (You're) [ты/вы/мы/они есть]");
            rulesText.AppendLine("   - He/She/It is (He's) [он/она/оно есть]");
            rulesText.AppendLine("   Примеры:");
            rulesText.AppendLine("   - I am a student. (Я студент.)");
            rulesText.AppendLine("   - She is happy. (Она счастлива.)");
            rulesText.AppendLine("   - We are friends. (Мы друзья.)\n");

            rulesText.AppendLine("5. ПРИТЯЖАТЕЛЬНЫЙ ПАДЕЖ");
            rulesText.AppendLine("   Чтобы показать принадлежность, используйте апостроф и S ('s):");
            rulesText.AppendLine("   - my friend's car (машина моего друга)");
            rulesText.AppendLine("   - Mary's book (книга Мэри)\n");

            rulesText.AppendLine("6. ОСНОВНЫЕ ВРЕМЕНА");
            rulesText.AppendLine("   Present Simple (Настоящее простое):");
            rulesText.AppendLine("   - Факты, регулярные действия. I work every day. (Я работаю каждый день.)");
            rulesText.AppendLine("   Past Simple (Прошедшее простое):");
            rulesText.AppendLine("   - Действия в прошлом. I worked yesterday. (Я работал вчера.)");
            rulesText.AppendLine("   Future Simple (Будущее простое):");
            rulesText.AppendLine("   - Действия в будущем. I will work tomorrow. (Я буду работать завтра.)");

            rulesText.AppendLine("7. СОЗДАТЕЛИ\n");
            rulesText.AppendLine("   - Пикулин К. М. ИУ8-91 МГТУ им. Баумана");
            // Загружаем собранный текст в RichTextBox
            rulesTextBox.Text = rulesText.ToString();
        }
    }
}
