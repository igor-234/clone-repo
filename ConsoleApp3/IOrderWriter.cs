using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface IOrderWriter
    {
        Order AddOrderForClient(int clientid, string description, decimal amount);
    }
}
