using System;
using VeterinaryClinic.Common;

namespace VeterinaryClinic.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Це потрібно, щоб українська мова нормально відображалась у консолі
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Робота ветеринарної клініки\n");

            // 1. Створюємо наш CRUD сервіс для собак
            ICrudService<Dog> dogService = new CrudService<Dog>();

            // 2. Створюємо кілька об'єктів (тварин)
            var dog1 = new Dog("Патрон", 3, "Джек-рассел-тер'єр") { IsVaccinated = true, Weight = 8.5 };
            var dog2 = new Dog("Рекс", 8, "Вівчарка") { IsVaccinated = true, Weight = 32.0 };

            // Підписуємося на подію зміни статусу для Патрона
            dog1.OnHealthStatusChanged += message => Console.WriteLine($"[СПОВІЩЕННЯ]: {message}");

            // 3. CREATE - Додаємо їх у сервіс
            dogService.Create(dog1);
            dogService.Create(dog2);
            Console.WriteLine("Собак успішно додано до бази.");

            // 4. READ ALL - Виводимо всіх тварин
            Console.WriteLine("\n - Список усіх собак у клініці - ");
            foreach (var dog in dogService.ReadAll())
            {
                // Тут ми використовуємо наш метод розширення IsSenior()
                string ageStatus = dog.IsSenior() ? "(Літня тварина)" : "(Молода тварина)";
                Console.WriteLine($"- {dog.Name}, Порода: {dog.Breed}, Вік: {dog.Age} {ageStatus}");
            }

            // 5. UPDATE - Оновлюємо дані та викликаємо подію
            Console.WriteLine("\n - Оновлення даних - ");
            dog1.Weight = 9.0;
            dog1.UpdateHealthStatus("Пройшов плановий огляд, здоровий!"); // Це викличе нашу подію (Event)
            dogService.Update(dog1);

            // 6. READ - Шукаємо конкретну тварину за Id
            Console.WriteLine("\n - Пошук за ID - ");
            var foundDog = dogService.Read(dog1.Id);
            if (foundDog != null)
            {
                Console.WriteLine($"Знайдено: {foundDog.Name}, актуальна вага: {foundDog.Weight} кг");
            }

            // 7. Використання статичних полів та методів
            Console.WriteLine("\n - Статистика - ");
            Console.WriteLine($"Всього тварин зареєстровано в системі: {Animal.TotalAnimalsRegistered}");

            var emergencyInfo = Appointment.CreateEmergency(dog2.Id);
            Console.WriteLine($"Створено терміновий прийом. Діагноз: {emergencyInfo.Diagnosis}, Час: {emergencyInfo.Date}");

            // 8. REMOVE - Видаляємо об'єкт
            Console.WriteLine("\n - Виписка тварини - ");
            dogService.Remove(dog2);
            Console.WriteLine($"{dog2.Name} виписаний(а) з клініки. Залишилось собак у базі: {System.Linq.Enumerable.Count(dogService.ReadAll())}");
                       
            // Демонстрація додаткового завдання
            Console.WriteLine("\n - Додаткове завдання: Збереження та Завантаження (JSON) - ");
            string filePath = "dogs_data.json";

            // Зберігаємо поточний стан сервісу у файл
            dogService.Save(filePath);
            Console.WriteLine($"Дані успішно збережено у файл: {filePath}");

            // Створюємо абсолютно новий пустий сервіс, щоб перевірити завантаження
            ICrudService<Dog> newDogService = new CrudService<Dog>();
            Console.WriteLine("Створено новий пустий сервіс.");

            // Завантажуємо дані з файлу
            newDogService.Load(filePath);
            Console.WriteLine("Дані завантажено з файлу у новий сервіс. Список собак:");

            foreach (var dog in newDogService.ReadAll())
            {
                Console.WriteLine($"- {dog.Name}, Вага: {dog.Weight} кг");
            }
            
            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}