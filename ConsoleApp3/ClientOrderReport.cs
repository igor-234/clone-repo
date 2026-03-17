using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    class ClientOrderReport : BaseReportGanerator
    {
        public ClientOrderReport(IClientReader clientReader, IOrderReader orderReader) : base(clientReader, orderReader) { }

        protected override void GenerateBody()
        {
            Console.WriteLine("\n Детальный отчет по заказам клиентов");
            var clients = _clientReader.GetAllClients();
            var allOrders = _orderReader.GetAllOrders();
            foreach (var client in clients)
            {
                Console.WriteLine($"\nКлиент: {client.Name}");
                var clientOrders = allOrders.Where(o => o.ClientId == client.Id);
                if (clientOrders.Any())
                {
                    foreach(var order in clientOrders)
                    {
                        Console.WriteLine($" - Заказ {order.Id}: {order.Description} на сумму {order.Amount:C}");
                    }
                }
                else
                {
                    Console.WriteLine("Заказов нет");
                }
            }
        }
    }
}
