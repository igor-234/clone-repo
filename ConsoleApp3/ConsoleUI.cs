using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3 
{
    class ConsoleUI
    {
        private readonly IClientWriter _clientWriter;
        private readonly IOrderWriter _orderWriter;
        private readonly IClientReader _clientReader;
        private readonly IOrderReader _orderReader;

        public ConsoleUI(IClientReader clientReader, IOrderReader orderReader, IClientWriter clientWriter, IOrderWriter orderWriter)
        {
            _clientReader = clientReader;
            _orderReader = orderReader;
            _clientWriter = clientWriter;
            _orderWriter = orderWriter;
        }


        public void Run()
        {
            var facade = new CrmFacade(_clientWriter, _orderWriter);
            facade.RegisterNewClientWithFirstOrder("Николай Петров", "Random@mail.ru", "Книга", 5);

            var builder = new SalesReportBuilder(_clientReader, _orderReader);
            var director = new ReportDirector();

            /*Console.WriteLine("Client List");
            sales.BuildSumary(builder);*/
            Console.WriteLine("Client List");
            director.BuildClientOnlyReport(builder);
            var clientReport = builder.GetResult();
            clientReport.DisplayReport();

            Console.WriteLine("Full Report");
            director.BuildFullReport(builder);
            var fullReport = builder.GetResult();
            fullReport.DisplayReport();
        }
    }
}
