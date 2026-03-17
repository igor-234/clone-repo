using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public abstract class BaseReportGanerator
    {
        protected readonly IClientReader _clientReader;
        protected readonly IOrderReader _orderReader;
        protected BaseReportGanerator(IClientReader clientReader, IOrderReader orderReader)
        {
            _clientReader = clientReader;
            _orderReader = orderReader;
        }
        public void Generate()
        {
            GenerateHeader();
            GenerateBody();
            GenerateFooter();
        }

        protected abstract void GenerateBody();
        protected virtual void GenerateHeader()
        {
            Console.WriteLine("========================");
            Console.WriteLine("  ОТЧЕТ ПО СИСТЕМЕ CRM  ");
            Console.WriteLine("========================");
        }
        protected virtual void GenerateFooter()
        {
            Console.WriteLine("======================================");
            Console.WriteLine($"Отчет сгенерирован: {DateTime.Now}");
            Console.WriteLine("======================================");
        }
    }
}
