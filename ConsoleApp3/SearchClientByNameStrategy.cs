using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    class SearchClientByNameStrategy : IClientSearchStrategy
    {
        private readonly string _name;
        public SearchClientByNameStrategy(string name)
        {
            _name = name.ToLower(); 
        }
        public bool isMatch(Client client)
        {
            return client.Name.ToLower().Contains(_name);
        }
    }
}
