using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VeterinaryClinic.Common; // Важливо!
using VeterinaryClinic.Infrastructure.Models;
using VeterinaryClinic.Infrastructure.Repositories;

namespace VeterinaryClinic.Infrastructure
{
    public class DbCrudServiceAsync<TModel> : ICrudServiceAsync<TModel>
        where TModel : AnimalModel
    {
        private readonly IRepository<TModel> _repository;

        public DbCrudServiceAsync(IRepository<TModel> repository)
        {
            _repository = repository;
        }

        public async Task<bool> CreateAsync(TModel element)
        {
            await _repository.AddAsync(element);
            return true;
        }

        public async Task<TModel> ReadAsync(Guid id) => await _repository.GetByIdAsync(id);
        public async Task<IEnumerable<TModel>> ReadAllAsync() => await _repository.GetAllAsync();

        public async Task<IEnumerable<TModel>> ReadAllAsync(int page, int amount)
        {
            var all = await _repository.GetAllAsync();
            return all.Skip((page - 1) * amount).Take(amount);
        }

        public async Task<bool> UpdateAsync(TModel element) { await _repository.Update(element); return true; }
        public async Task<bool> RemoveAsync(TModel element) { await _repository.Delete(element); return true; }
        public async Task<bool> SaveAsync() => await Task.FromResult(true);

        // Ці методи можна залишити порожніми або просто кинути виключення
        public System.Collections.IEnumerator GetEnumerator() => throw new NotImplementedException();
        System.Collections.Generic.IEnumerator<TModel> System.Collections.Generic.IEnumerable<TModel>.GetEnumerator() => throw new NotImplementedException();
    }
}