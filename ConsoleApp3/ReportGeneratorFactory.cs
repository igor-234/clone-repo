using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public abstract class ReportGeneratorFactory
    {
        public abstract BaseReportGanerator CreateGenerator(IClientReader clientReader, IOrderReader orderReader);
    }
}
