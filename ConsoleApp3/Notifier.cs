using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    class Notifier
    {

        public void OnClientAdded(Client client)
        {
           Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Уведомление]: Добавлен новый клиент {client.Name} с {client.Email}");
            Console.ResetColor();
        }
    }
}
