using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface IClientReader
    {
        IEnumerable<Client> GetAllClients();

        IEnumerable<Client> FindClients(IClientSearchStrategy strategy);
    }
}
