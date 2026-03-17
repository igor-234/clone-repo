using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public abstract class BaseRepository<T>: IRepository<T> where T : class, IEntity
    {
        private readonly IStorage<T> _storage;
        protected List<T> _items;

        protected BaseRepository(IStorage<T> storage)
        {
            _storage = storage;
            _items = _storage.Load();
        }
        public void Add(T entity) => _items.Add(entity);
        public IEnumerable<T> GetAll() => _items;
        public abstract T GetById(int id);

        public async Task SaveAsync()
        {
           await _storage.SaveAsync(_items);
        }

        public int GetNextId()
        {
            return _items.Any() ? _items.Max(e => e.Id) + 1 : 1;
        }
    }
}
