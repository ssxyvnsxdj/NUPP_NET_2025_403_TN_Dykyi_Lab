using System;

namespace VeterinaryClinic.Common
{
    public class Cat : Animal
    {
        public bool IsIndoor { get; set; }
        public string FurColor { get; set; }
        public double Weight { get; set; }

        private static readonly Random _random = new Random();
        private static readonly string[] _colors = { "Чорний", "Білий", "Рудий", "Сірий" };
        private static readonly string[] _names = { "Мурзік", "Сніжок", "Барсік", "Рижик", "Кекс" };

        // Конструктори
        public Cat(string name, int age, bool isIndoor) : base(name, age)
        {
            IsIndoor = isIndoor;
        }

        // Статичний метод для Лабораторної №2
        public static Cat CreateNew()
        {
            string name = _names[_random.Next(_names.Length)];
            string color = _colors[_random.Next(_colors.Length)];
            int age = _random.Next(1, 20);

            return new Cat(name, age, _random.Next(2) == 1)
            {
                FurColor = color,
                // Генеруємо випадкову вагу від 1.0 до 9.0 кг
                Weight = Math.Round(_random.NextDouble() * 8 + 1, 1)
            };
        }
    }
}