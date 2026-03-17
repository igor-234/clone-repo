using System;
using System.Collections.Generic;
using System.Text;
using static ConsoleApp3.Program;

namespace ConsoleApp3
{
    internal class ClientRepository: BaseRepository<Client>, IClientRepository
    {
        public ClientRepository(IStorage<Client> storage) : base(storage) { }
        public override Client GetById(int id)
        {
            return _items.FirstOrDefault(c => c.Id == id);
        }     
    }
}
