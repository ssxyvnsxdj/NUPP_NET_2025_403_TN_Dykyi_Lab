using System;

namespace VeterinaryClinic.Common
{
    public abstract class Animal : IEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        // Статичні поля і конструктори
        public static int TotalAnimalsRegistered { get; protected set; }

        static Animal()
        {
            TotalAnimalsRegistered = 0;
        }

        // Делегати та Події
        public delegate void HealthStatusChangedHandler(string message);
        public event HealthStatusChangedHandler OnHealthStatusChanged;

        // Конструктори
        protected Animal(string name, int age)
        {
            Id = Guid.NewGuid();
            Name = name;
            Age = age;
            TotalAnimalsRegistered++;
        }

        // Методи
        public void UpdateHealthStatus(string status)
        {
            OnHealthStatusChanged?.Invoke($"Статус тварини {Name}: {status}");
        }
    }
}