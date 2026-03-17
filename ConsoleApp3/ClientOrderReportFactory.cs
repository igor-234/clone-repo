using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class ClientOrderReportFactory : ReportGeneratorFactory
    {
        public override BaseReportGanerator CreateGenerator(IClientReader clientReader, IOrderReader orderReader)
        {
            return new ClientOrderReport(clientReader, orderReader);
        }
    }
}
