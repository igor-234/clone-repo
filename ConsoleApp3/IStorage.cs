using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface IStorage<T>
    {
        Task SaveAsync (List<T> items);
        List<T> Load ();
    }
}
