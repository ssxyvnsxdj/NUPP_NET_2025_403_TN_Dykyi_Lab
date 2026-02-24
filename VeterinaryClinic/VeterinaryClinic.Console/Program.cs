using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Infrastructure;
using VeterinaryClinic.Infrastructure.Models;
using VeterinaryClinic.Infrastructure.Repositories;

namespace VeterinaryClinic.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Ветеринарна клініка\n");

            using (var context = new VeterinaryClinicContext())
            {
                try
                {
                    // Створюємо базу та таблиці за схемою TPT
                    await context.Database.EnsureCreatedAsync();

                    // 1. СТВОРЮЄМО ВЛАСНИКА
                    var owner = new OwnerModel
                    {
                        Id = Guid.NewGuid(),
                        FullName = "Іван Петренко"
                    };
                    await context.Owners.AddAsync(owner);
                    await context.SaveChangesAsync();
                    Console.WriteLine($"[Дія]: Власник {owner.FullName} доданий.");

                    // 2. СТВОРЮЄМО СОБАКУ, ПРИВ'ЯЗАНУ ДО ВЛАСНИКА
                    var dogRepository = new BaseRepository<DogModel>(context);
                    var dbService = new DbCrudServiceAsync<DogModel>(dogRepository);

                    var newDog = new DogModel
                    {
                        Id = Guid.NewGuid(),
                        Name = "Барон",
                        Age = 4,
                        Breed = "Вівчарка",
                        Weight = 28.5,
                        OwnerId = owner.Id // Прив'язуємо до існуючого ID власника
                    };

                    Console.WriteLine($"[Дія]: Додаємо собаку {newDog.Name} у базу даних...");
                    await dbService.CreateAsync(newDog);
                    await context.SaveChangesAsync();
                    Console.WriteLine("[Результат]: Дані успішно збережено!");

                    // 3. ЧИТАННЯ ТА ПАГІНАЦІЯ
                    var dogs = await dbService.ReadAllAsync();
                    Console.WriteLine($"\n[БД]: Список усіх собак ({dogs.Count()}):");
                    foreach (var d in dogs)
                    {
                        Console.WriteLine($"- {d.Name} (Порода: {d.Breed}, Власник: {owner.FullName})");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Помилка]: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"Деталі: {ex.InnerException.Message}");
                }
            }

            Console.WriteLine("\nРоботу завершено. Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}