using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface IClientSearchStrategy
    {
        public bool isMatch(Client Client);
    }
}
