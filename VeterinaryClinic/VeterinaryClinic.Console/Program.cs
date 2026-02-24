using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using VeterinaryClinic.Common;

namespace VeterinaryClinic.ConsoleApp
{
    class Program
    {
        // 1. Примітив синхронізації lock для захисту спільного ресурсу
        private static readonly object _lockObj = new object();
        private static int _puppyCount = 0;

        // 2. Примітив синхронізації AutoResetEvent для координації потоків
        private static AutoResetEvent _waitHandle = new AutoResetEvent(false);

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Ветеринарна клініка\n");

            string filePath = "dogs_data_async.json";
            ICrudServiceAsync<Dog> dogService = new CrudServiceAsync<Dog>(filePath);

            Console.WriteLine("1. Паралельна генерація 1000 об'єктів...");

            // Використання класу Parallel для створення 1000 об'єктів
            Parallel.For(0, 1000, i =>
            {
                // Створення випадкового собаки
                var newDog = Dog.CreateNew();

                // Демонстрація lock: безпечно рахуємо цуценят (вік менше 2 років) у багатьох потоках
                if (newDog.Age < 2)
                {
                    lock (_lockObj)
                    {
                        _puppyCount++;
                    }
                }

                dogService.CreateAsync(newDog).GetAwaiter().GetResult();
            });

            Console.WriteLine($"Генерацію завершено. Випадково згенеровано цуценят: {_puppyCount}");

            // Демонстрація AutoResetEvent
            Console.WriteLine("\n2. Демонстрація AutoResetEvent...");
            _ = Task.Run(() =>
            {
                Console.WriteLine("   [Потік 2] Виконує фонову роботу (імітація)...");
                Thread.Sleep(1000);
                Console.WriteLine("   [Потік 2] Роботу завершено, даю сигнал основному потоку.");
                _waitHandle.Set();
            });

            Console.WriteLine("   [Основний потік] Чекаю на сигнал від Потоку 2...");
            _waitHandle.WaitOne();
            Console.WriteLine("   [Основний потік] Сигнал отримано, продовжую роботу.");

            // Отримання всіх даних з сервісу (Асинхронно)
            var allDogs = await dogService.ReadAllAsync();
            var dogsList = allDogs.ToList();

            // Знаходження min, max та avg за допомогою LINQ
            Console.WriteLine("\n3. Статистика (LINQ):");
            var minWeight = dogsList.Min(d => d.Weight);
            var maxWeight = dogsList.Max(d => d.Weight);
            var avgWeight = dogsList.Average(d => d.Weight);

            Console.WriteLine($"- Мінімальна вага собаки: {minWeight} кг");
            Console.WriteLine($"- Максимальна вага собаки: {maxWeight} кг");
            Console.WriteLine($"- Середня вага собаки: {Math.Round(avgWeight, 2)} кг");

            // Демонстрація пагінації
            Console.WriteLine("\n4. Демонстрація пагінації (Сторінка 2, 5 елементів):");
            var page2 = await dogService.ReadAllAsync(2, 5);
            foreach (var dog in page2)
            {
                Console.WriteLine($"   - {dog.Name} (Порода: {dog.Breed}, Вага: {dog.Weight} кг, Вік: {dog.Age})");
            }

            // Асинхронне збереження згенерованої колекції у файл
            Console.WriteLine("\n5. Збереження колекції у файл...");
            bool isSaved = await dogService.SaveAsync();
            if (isSaved)
            {
                Console.WriteLine($"Дані успішно збережено у файл: {filePath}");
            }
            else
            {
                Console.WriteLine("Помилка під час збереження файлу.");
            }

            Console.WriteLine("\nУсі завдання виконано. Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}