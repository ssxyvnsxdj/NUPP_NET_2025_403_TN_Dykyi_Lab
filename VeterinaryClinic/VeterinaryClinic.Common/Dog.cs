using System;

namespace VeterinaryClinic.Common
{
    public class Dog : Animal
    {
        public string Breed { get; set; }
        public bool IsVaccinated { get; set; }
        public double Weight { get; set; }

        private static readonly Random _random = new Random();
        private static readonly string[] _breeds = { "Вівчарка", "Такса", "Мопс", "Ретривер", "Хаскі" };
        private static readonly string[] _names = { "Рекс", "Патрон", "Барбос", "Дружок", "Шарік" };

        // Конструктори
        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }

        // Статичний метод для Лабораторної №2
        public static Dog CreateNew()
        {
            string name = _names[_random.Next(_names.Length)];
            string breed = _breeds[_random.Next(_breeds.Length)];
            int age = _random.Next(1, 15);

            return new Dog(name, age, breed)
            {
                IsVaccinated = _random.Next(2) == 1,
                // Генеруємо випадкову вагу від 2.0 до 37.0 кг
                Weight = Math.Round(_random.NextDouble() * 35 + 2, 1)
            };
        }
    }
}