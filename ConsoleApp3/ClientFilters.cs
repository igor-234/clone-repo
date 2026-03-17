using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    class ClientFilters
    {
        public static bool isFromMail (Client client)
        {
            return client.Email == "sample@mail.ru";
        }

        public static bool osTomName(Client client)
        {
            return client.Name == "Tom";
        }
    }
}
