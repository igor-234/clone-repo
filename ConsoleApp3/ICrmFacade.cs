using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface ICrmFacade
    {
        void RegisterNewClientWithFirstOrder(
            string clientName,
            string clientEmail,
            string orderDescription,
            decimal orderAmount);
    }
}
