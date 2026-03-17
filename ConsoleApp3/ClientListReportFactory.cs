using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class ClientListReportFactory : ReportGeneratorFactory
    {
        public override BaseReportGanerator CreateGenerator(IClientReader clientReader, IOrderReader orderReader)
        {
            return new ClientListReport(clientReader, orderReader);
        }
    }
}

