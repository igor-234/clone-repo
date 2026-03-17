using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    interface IRepository<T> where T : class, IEntity
    {
        IEnumerable<T> GetAll();
        T GetById(int id);
        void Add(T entity);
        Task SaveAsync();

        int GetNextId();
    }
}
