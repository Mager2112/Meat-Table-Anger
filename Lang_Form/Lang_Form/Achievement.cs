// This is a personal academic project. Dear PVS-Studio, please check it.
// PVS-Studio Static Code Analyzer for C, C++, C#, and Java: https://pvs-studio.com
using System;

namespace Lang_Form
{
    public class Achievement
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime DateEarned { get; set; }

        // Пустой конструктор для сериализации
        public Achievement() { }

        public Achievement(string name, string description, DateTime dateEarned)
        {
            Name = name;
            Description = description;
            DateEarned = dateEarned;
        }
    }
}