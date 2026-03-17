using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConsoleApp3
{
    public class CrmFacade : ICrmFacade
    {
        private readonly IClientWriter _clientWriter;
        private readonly IOrderWriter _orderWriter;


        public CrmFacade (IClientWriter clientWriter, IOrderWriter orderWriter)
        {
            _clientWriter = clientWriter;
            _orderWriter = orderWriter;
        }
        public void RegisterNewClientWithFirstOrder(string clientName, string clientEmail, string orderDescription, decimal orderAmount)
        {
            Console.WriteLine("\n[Facade] Регистрация нового клиента и создание нового заказа");
            var client = _clientWriter.AddClient(clientName, clientEmail);
            _orderWriter.AddOrderForClient(client.Id, orderDescription, orderAmount);
            Console.WriteLine("[Facade] Сценарий успешно завершен");
        }
    }
}
