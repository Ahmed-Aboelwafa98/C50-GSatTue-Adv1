using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment10
{
    internal interface IRepository<T>
    {
        void Add(T item);
        T? GetById(int id);
        IEnumerable<T> GetAll();
        void Update(int id, T item);
        bool Delete(int id);
    }
}
