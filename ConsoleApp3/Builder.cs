using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public interface IReportBuilder
    {
        public void Reset();
        public void BuildTitle(string title);
        public void ClientSection();

        public void BuildOrderSection();
        public void BuildSumary();
        Report GetResult();
    }
}
