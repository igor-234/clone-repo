using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class SalesReportBuilder : IReportBuilder
    {
        private Report _report;
        private IClientReader _clientReader;
        private IOrderReader _orderReader;

        public SalesReportBuilder(IClientReader clientReader, IOrderReader orderReader)
        {
            _clientReader = clientReader;
            _orderReader = orderReader;
            Reset();
        }
        public void BuildOrderSection()
        {
            _report.AddPart("---Секция заказов---");
            var orders = _orderReader.GetAllOrders();
            foreach (var order in orders)
            {
                _report.AddPart(order.ToString());
            }
        }

        public void BuildSumary()
        {
            _report.AddPart("---Итоговая сводка---");
            _report.AddPart($"Всего клиентов: {_clientReader.GetAllClients().Count()}");
            _report.AddPart($"Всего заказов: {_orderReader.GetAllOrders().Count()}");
        }

        public void BuildTitle(string title)
        {
            _report.AddPart($"-----{title.ToUpper()}-----");
            
        }

        public void ClientSection()
        {
            _report.AddPart("---Секция клиентов---");
            var clients = _clientReader.GetAllClients();
            foreach(var client in clients)
            {
                _report.AddPart(client.ToString());
            }
        }

        public Report GetResult()
        {
           return _report;
        }

        public void Reset()
        {
            _report = new Report();
        }
    }
}
