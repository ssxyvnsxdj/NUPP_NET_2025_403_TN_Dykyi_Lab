using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using VeterinaryClinic.Common;

namespace VeterinaryClinic.Tests
{
    // Реалізуємо IDisposable, щоб прибирати за собою тестові файли після виконання тестів
    public class CrudServiceAsyncTests : IDisposable
    {
        private readonly string _testFilePath;
        private readonly ICrudServiceAsync<Dog> _service;

        public CrudServiceAsyncTests()
        {
            // Генеруємо унікальне ім'я файлу для кожного запуску, щоб тести не конфліктували
            _testFilePath = $"{Guid.NewGuid()}_test_data.json";
            _service = new CrudServiceAsync<Dog>(_testFilePath);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddElement_AndReturnTrue()
        {
            // Arrange (Підготовка)
            var dog = new Dog("ТестДог", 3, "Мопс");

            // Act (Дія)
            bool result = await _service.CreateAsync(dog);
            var allDogs = await _service.ReadAllAsync();

            // Assert (Перевірка результату)
            Assert.True(result);
            Assert.Single(allDogs); // Перевіряємо, що в колекції рівно 1 елемент
            Assert.Equal("ТестДог", allDogs.First().Name);
        }

        [Fact]
        public async Task ReadAsync_ShouldReturnCorrectElement()
        {
            // Arrange
            var dog = new Dog("Рекс", 5, "Вівчарка");
            await _service.CreateAsync(dog);

            // Act
            var foundDog = await _service.ReadAsync(dog.Id);

            // Assert
            Assert.NotNull(foundDog);
            Assert.Equal(dog.Id, foundDog.Id);
        }

        [Fact]
        public async Task UpdateAsync_ShouldModifyExistingElement()
        {
            // Arrange
            var dog = new Dog("Байрактар", 2, "Такса");
            await _service.CreateAsync(dog);

            // Змінюємо дані
            dog.Weight = 15.5;

            // Act
            bool updateResult = await _service.UpdateAsync(dog);
            var updatedDog = await _service.ReadAsync(dog.Id);

            // Assert
            Assert.True(updateResult);
            Assert.Equal(15.5, updatedDog.Weight);
        }

        [Fact]
        public async Task ReadAllAsync_Pagination_ShouldReturnCorrectAmount()
        {
            // Arrange - Додаємо 5 собак
            for (int i = 0; i < 5; i++)
            {
                await _service.CreateAsync(new Dog($"Собака {i}", i, "Дворняга"));
            }

            // Act - Беремо 2-гу сторінку, де на кожній по 2 елементи
            var pagedResult = await _service.ReadAllAsync(page: 2, amount: 2);

            // Assert
            Assert.Equal(2, pagedResult.Count());
            // Перевіряємо, що це саме ті собаки (індекси 2 і 3, бо пропускаємо перших двох)
            Assert.Equal("Собака 2", pagedResult.First().Name);
        }

        // Очищення файлів після тестів
        public void Dispose()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }
    }
}