using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class ReportDirector
    {
        public void BuildFullReport(IReportBuilder builder)
        {
            builder.Reset();
            builder.BuildTitle("Полный отчет по продажам");
            builder.ClientSection();
            builder.BuildOrderSection();
            builder.BuildSumary();
        }
        public void BuildClientOnlyReport(IReportBuilder builder)
        {
            builder.Reset();
            builder.BuildTitle("Отчет по клиентам");
            builder.ClientSection(); 
            builder.BuildSumary();
        }
    }
}
