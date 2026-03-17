using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface IClientWriter
    {
        Client AddClient(string name, string email);

    }
}
