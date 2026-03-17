using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    class SearchClientByEmailStrategy : IClientSearchStrategy
    {
        private readonly string _email;
        public SearchClientByEmailStrategy(string Email)
        {
            _email = Email.ToLower();
        }
        public bool isMatch(Client client)
        {
            return client.Email.ToLower().Contains(_email);
        }
    }
}
