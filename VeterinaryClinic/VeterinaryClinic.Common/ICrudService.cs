using System;
using System.Collections.Generic;

namespace VeterinaryClinic.Common
{
    public interface ICrudService<T>
    {
        void Create(T element);
        T Read(Guid id);
        IEnumerable<T> ReadAll();
        void Update(T element);
        void Remove(T element);

        // Нові методи для додаткового завдання
        void Save(string filePath);
        void Load(string filePath);
    }
}