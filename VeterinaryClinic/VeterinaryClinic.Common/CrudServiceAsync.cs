using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace VeterinaryClinic.Common
{
    // Клас реалізує асинхронний інтерфейс та базовий IEnumerable<T>
    public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : IEntity
    {
        // Вбудована колекція для зберігання даних
        private readonly List<T> _items = new List<T>();
        private readonly string _filePath;

        // Примітив синхронізації для багатопотоковості (замість звичайного lock)
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public CrudServiceAsync(string filePath)
        {
            _filePath = filePath;
        }

        public async Task<bool> CreateAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                _items.Add(element);
                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<T> ReadAsync(Guid id)
        {
            await _semaphore.WaitAsync();
            try
            {
                return _items.FirstOrDefault(x => x.Id == id);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                return _items.ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // Реалізація пагінації за допомогою LINQ
        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            await _semaphore.WaitAsync();
            try
            {
                return _items.Skip((page - 1) * amount).Take(amount).ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> UpdateAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                var index = _items.FindIndex(x => x.Id == element.Id);
                if (index != -1)
                {
                    _items[index] = element;
                    return true;
                }
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> RemoveAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                var index = _items.FindIndex(x => x.Id == element.Id);
                if (index != -1)
                {
                    _items.RemoveAt(index);
                    return true;
                }
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // Асинхронне збереження колекції у файл
        public async Task<bool> SaveAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                using FileStream createStream = File.Create(_filePath);
                var options = new JsonSerializerOptions { WriteIndented = true };
                await JsonSerializer.SerializeAsync(createStream, _items, options);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // Реалізація IEnumerable<T>
        public IEnumerator<T> GetEnumerator()
        {
            List<T> copy;
            _semaphore.Wait();
            try
            {
                copy = _items.ToList();
            }
            finally
            {
                _semaphore.Release();
            }
            return copy.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}