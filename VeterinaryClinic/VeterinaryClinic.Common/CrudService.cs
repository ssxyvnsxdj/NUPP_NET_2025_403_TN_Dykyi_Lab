using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace VeterinaryClinic.Common
{
    public class CrudService<T> : ICrudService<T> where T : IEntity
    {
        private readonly List<T> _items = new List<T>();

        public void Create(T element) => _items.Add(element);

        public T Read(Guid id) => _items.FirstOrDefault(item => item.Id == id);

        public IEnumerable<T> ReadAll() => _items;

        public void Update(T element)
        {
            var existingItem = Read(element.Id);
            if (existingItem != null)
            {
                var index = _items.IndexOf(existingItem);
                _items[index] = element;
            }
        }

        public void Remove(T element)
        {
            var existingItem = Read(element.Id);
            if (existingItem != null)
            {
                _items.Remove(existingItem);
            }
        }

        // --- Реалізація додаткового завдання ---

        public void Save(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(_items, options);
            File.WriteAllText(filePath, jsonString);
        }

        public void Load(string filePath)
        {
            if (File.Exists(filePath))
            {
                string jsonString = File.ReadAllText(filePath);
                var loadedItems = JsonSerializer.Deserialize<List<T>>(jsonString);

                if (loadedItems != null)
                {
                    _items.Clear();
                    _items.AddRange(loadedItems);
                }
            }
        }
    }
}